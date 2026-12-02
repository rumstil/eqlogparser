using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using EQLogParser;


namespace LogSync
{
    /// <summary>
    /// This class handles sending data to the raidloot.com website.
    /// Not thread-safe: all methods should be called from the UI thread (await continuations resume there too).
    /// </summary>
    public class Uploader : IDisposable  
    {
        /// <summary>
        /// The uploader becomes ready after the Hello() method completes a version check.
        /// </summary>
        public bool IsReady { get; private set; }
        
        private HttpClient httpClient;
        private string uploadUrl = "https://www.raidloot.com";
        //private string uploadUrl = "http://localhost:61565";
        private HashSet<string> completed;
        // uploads currently in flight, so a second request for the same fight joins the first instead of sending a duplicate
        private Dictionary<string, Task<bool>> pending;
        private Task<bool> hello;
        private string privateKey;
        private Action<string> logger;
        

        public Uploader(Action<string> logger)
        {
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("User-Agent", "LogSync v1");
            completed = new HashSet<string>();
            pending = new Dictionary<string, Task<bool>>();
            this.logger = logger;
        }

        public void Dispose()
        {
            httpClient.Dispose();
        }

        public void LaunchBrowser()
        {
            // launch the website using the private key
            // this page will redirect away so the user doesn't share their private key by accident
            Process.Start(new ProcessStartInfo(uploadUrl + "/logs/browse/" + privateKey) { UseShellExecute = true });
        }

        /// <summary>
        /// Initialize the privateKey and perform a version compatibility check using the User-Agent header.
        /// </summary>
        public Task<bool> Hello(IConfigAdapter config)
        {
            // if a check is already running then share it rather than starting another
            if (hello == null || hello.IsCompleted)
                hello = HelloCore(config);
            return hello;
        }

        private async Task<bool> HelloCore(IConfigAdapter config)
        {
            privateKey = config.Read("privateKey");
            if (String.IsNullOrEmpty(privateKey))
            {
                privateKey = Guid.NewGuid().ToString();
                config.Write("privateKey", privateKey);
            }

            logger("Checking if your version is still compatible with " + uploadUrl);
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", privateKey);
            try
            {
                var result = await httpClient.GetAsync(uploadUrl + "/logs/hello");
                logger(await result.Content.ReadAsStringAsync());
                IsReady = result.IsSuccessStatusCode;
                return IsReady;
            }
            catch (Exception ex)
            {
                logger("Login failed: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Allow a fight to be uploaded again (e.g. after it has been renamed).
        /// </summary>
        public void Forget(string id)
        {
            completed.Remove(id);
        }

        public Task<bool> UploadFight(FightInfo f)
        {
            // don't upload the same thing multiple times
            if (completed.Contains(f.ID))
            {
                logger("Already uploaded " + f.Name);
                return Task.FromResult(true);
            }

            // if this fight is already being uploaded then share the result of that upload
            if (pending.TryGetValue(f.ID, out var task))
                return task;

            task = UploadFightTracked(f);
            // a task that already completed synchronously has nothing to share (and its finally block has already run)
            if (!task.IsCompleted)
                pending[f.ID] = task;
            return task;
        }

        private async Task<bool> UploadFightTracked(FightInfo f)
        {
            try
            {
                return await UploadFightCore(f);
            }
            finally
            {
                pending.Remove(f.ID);
            }
        }

        private async Task<bool> UploadFightCore(FightInfo f)
        {
            logger("Uploading " + f.Name);
            var json = JsonSerializer.Serialize(f);
            //File.WriteAllText(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\sample.json", json);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                //var result = await httpClient.PostAsync(uploadUrl + "/logs/fight/" + privateKey, content);
                var result = await httpClient.PostAsync(uploadUrl + "/logs/fight", content);
                if (result.IsSuccessStatusCode)
                {
                    completed.Add(f.ID);
                    //logger("Upload completed.");
                    return true;
                }
                else
                {
                    logger("Upload error: " + result.StatusCode + " " + await result.Content.ReadAsStringAsync());
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger("Upload error: " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Upload a batch of loot. The caller must not modify the list until the returned task completes.
        /// </summary>
        public async Task<bool> UploadLoot(IReadOnlyList<LootInfo> items)
        {
            logger("Uploading " + items.Count + " item drops");
            var json = JsonSerializer.Serialize(items);
            //logger(json);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            try
            {
                var result = await httpClient.PostAsync(uploadUrl + "/logs/loot", content);
                if (result.IsSuccessStatusCode)
                {
                    //logger("Upload completed.");
                    return true;
                }
                else
                {
                    logger("Upload failed: " + result.StatusCode + " " + await result.Content.ReadAsStringAsync());
                    return false;
                }
            }
            catch (Exception ex)
            {
                logger("Upload error: " + ex.Message);
                return false;
            }
        }

    }
}
