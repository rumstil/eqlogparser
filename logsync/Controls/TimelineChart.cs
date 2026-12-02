using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using EQLogParser;

namespace LogSync
{
    public enum TimelineMetric
    {
        /// <summary>Damage dealt per second (pets are included with their owners).</summary>
        Damage,
        /// <summary>Melee damage taken per second.</summary>
        DamageTaken,
        /// <summary>Healing done per second (pets are included with their owners).</summary>
        Healing,
    }

    /// <summary>
    /// A lightweight line chart showing a per-second rate (damage, damage taken or healing) over the course of a fight.
    /// Shows the top few participants as lines, plus the total as a shaded area for small groups.
    /// Hovering shows the values at that point in time.
    /// </summary>
    public class TimelineChart : Control
    {
        private class Series
        {
            public string Name;
            public Color Color;
            public float[] Values;
        }

        // colorblind-friendly categorical palette
        private static readonly Color[] Palette =
        {
            Color.FromArgb(0x1f, 0x77, 0xb4),
            Color.FromArgb(0xff, 0x7f, 0x0e),
            Color.FromArgb(0x2c, 0xa0, 0x2c),
            Color.FromArgb(0xd6, 0x27, 0x28),
            Color.FromArgb(0x94, 0x67, 0xbd),
            Color.FromArgb(0x8c, 0x56, 0x4b),
        };

        private readonly List<Series> players = new List<Series>();
        private Series total;
        // the total is only drawn for small groups; with many participants it dwarfs the individual lines
        private bool showTotal;
        private int interval = 6;
        private int ticks;
        private int hoverTick = -1;
        private Rectangle plot;

        /// <summary>
        /// Maximum number of player lines to draw.
        /// </summary>
        [System.ComponentModel.DefaultValue(6)]
        public int MaxPlayers { get; set; } = 6;

        /// <summary>
        /// The total is only drawn when there are at most this many participants. It's still listed when hovering.
        /// </summary>
        [System.ComponentModel.DefaultValue(10)]
        public int MaxParticipantsForTotal { get; set; } = 10;

        /// <summary>
        /// Which per-interval series to chart.
        /// </summary>
        [System.ComponentModel.DefaultValue(TimelineMetric.Damage)]
        public TimelineMetric Metric { get; set; } = TimelineMetric.Damage;

        private string emptyText = "Select a fight to see its timeline.";

        public TimelineChart()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = SystemColors.Window;
            ForeColor = SystemColors.WindowText;
        }

        public void SetFight(FightInfo f)
        {
            players.Clear();
            total = null;
            showTotal = false;
            ticks = 0;
            hoverTick = -1;

            emptyText = "Select a fight to see its timeline.";
            if (f != null)
            {
                interval = Math.Max(1, f.IntervalDuration);
                emptyText = Metric switch
                {
                    TimelineMetric.DamageTaken => "No melee damage was taken in this fight.",
                    TimelineMetric.Healing => "No healing was done in this fight.",
                    _ => "No damage was dealt in this fight.",
                };

                // rank by the charted series itself so the lines always add up to the total.
                // (pet damage and healing intervals have been merged into their owners)
                var sources = f.Participants
                    .Select(p => (p.Name, Values: GetSeries(p)))
                    .Where(x => x.Values.Any(v => v > 0))
                    .OrderByDescending(x => x.Values.Sum(v => (long)v))
                    .ToList();
                ticks = sources.Select(x => x.Values.Count).DefaultIfEmpty(0).Max();

                if (ticks > 0)
                {
                    var sum = new float[ticks];
                    foreach (var p in sources)
                        for (var i = 0; i < p.Values.Count; i++)
                            sum[i] += p.Values[i] / (float)interval;
                    // the parser only tracks melee damage taken per interval
                    var totalName = Metric == TimelineMetric.DamageTaken ? "Total melee" : "Total";
                    total = new Series { Name = totalName, Color = SystemColors.ControlDark, Values = sum };
                    showTotal = sources.Count <= MaxParticipantsForTotal;

                    var i2 = 0;
                    foreach (var p in sources.Take(MaxPlayers))
                    {
                        var values = new float[ticks];
                        for (var i = 0; i < p.Values.Count; i++)
                            values[i] = p.Values[i] / (float)interval;
                        players.Add(new Series { Name = p.Name, Color = Palette[i2++ % Palette.Length], Values = values });
                    }
                }
            }

            Invalidate();
        }

        private List<int> GetSeries(FightParticipant p)
        {
            return Metric switch
            {
                TimelineMetric.DamageTaken => p.TankDPS,
                TimelineMetric.Healing => p.HPS,
                _ => p.DPS,
            };
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var tick = -1;
            if (ticks > 0 && plot.Width > 0 && e.X >= plot.Left - 4 && e.X <= plot.Right + 4)
                tick = (int)Math.Round(XToTick(e.X));
            tick = Math.Clamp(tick, -1, ticks - 1);
            if (tick != hoverTick)
            {
                hoverTick = tick;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hoverTick != -1)
            {
                hoverTick = -1;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.Clear(BackColor);

            if (total == null || ticks == 0)
            {
                TextRenderer.DrawText(g, emptyText, Font, ClientRectangle, SystemColors.GrayText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
                return;
            }

            var lineHeight = Font.Height;
            var pad = lineHeight / 2;
            // scale to whatever is drawn so the lines use the full height when the total is hidden
            var maxValue = NiceCeiling(showTotal ? total.Values.Max() : players.Max(x => x.Values.Max()));

            // legend across the top
            var legendBottom = DrawLegend(g, pad, pad, Width - pad * 2);

            // axes
            var yLabelWidth = TextRenderer.MeasureText(FightUtils.FormatNum((long)maxValue), Font).Width + pad;
            plot = new Rectangle(pad + yLabelWidth, legendBottom + pad, Width - pad * 3 - yLabelWidth, Height - legendBottom - pad * 2 - lineHeight - pad);
            if (plot.Width < 20 || plot.Height < 20)
                return;

            using var gridPen = new Pen(SystemColors.ControlLight);
            const int gridLines = 4;
            for (var i = 0; i <= gridLines; i++)
            {
                var value = maxValue * i / gridLines;
                var y = ValueToY(value, maxValue);
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                var label = FightUtils.FormatNum((long)value);
                var size = TextRenderer.MeasureText(label, Font);
                TextRenderer.DrawText(g, label, Font, new Point(plot.Left - size.Width - pad / 2, (int)y - size.Height / 2), SystemColors.GrayText);
            }

            // time labels: pick a step that leaves room between labels
            var sampleWidth = TextRenderer.MeasureText("00:00", Font).Width + pad * 2;
            var maxLabels = Math.Max(1, plot.Width / sampleWidth);
            var step = Math.Max(1, (int)Math.Ceiling((ticks - 1) / (double)maxLabels));
            for (var t = 0; t < ticks; t += step)
            {
                var label = FormatTime(t * interval);
                var size = TextRenderer.MeasureText(label, Font);
                var x = TickToX(t);
                TextRenderer.DrawText(g, label, Font, new Point((int)x - size.Width / 2, plot.Bottom + pad / 2), SystemColors.GrayText);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // total as a shaded area
            var totalPoints = ToPoints(total.Values, maxValue);
            if (showTotal && totalPoints.Length > 1)
            {
                var area = new List<PointF>(totalPoints);
                area.Add(new PointF(totalPoints[^1].X, plot.Bottom));
                area.Add(new PointF(totalPoints[0].X, plot.Bottom));
                using var areaBrush = new SolidBrush(Color.FromArgb(50, total.Color));
                g.FillPolygon(areaBrush, area.ToArray());
                using var totalPen = new Pen(total.Color, 1.5f);
                g.DrawLines(totalPen, totalPoints);
            }

            // players drawn in reverse so the top player ends up on top
            var lineWidth = Math.Max(2f, lineHeight / 8f);
            for (var i = players.Count - 1; i >= 0; i--)
            {
                var points = ToPoints(players[i].Values, maxValue);
                if (points.Length < 2)
                    continue;
                using var pen = new Pen(players[i].Color, lineWidth) { LineJoin = LineJoin.Round };
                g.DrawLines(pen, points);
            }

            g.SmoothingMode = SmoothingMode.None;

            if (hoverTick >= 0)
                DrawHover(g, maxValue, pad);
        }

        private int DrawLegend(Graphics g, int left, int top, int width)
        {
            var x = left;
            var y = top;
            var lineHeight = Font.Height;
            var swatch = lineHeight * 2 / 3;
            foreach (var s in showTotal ? players.Prepend(total) : players)
            {
                var textWidth = TextRenderer.MeasureText(s.Name, Font).Width;
                var itemWidth = swatch + 4 + textWidth + lineHeight;
                if (x + itemWidth > left + width && x > left)
                {
                    x = left;
                    y += lineHeight + 2;
                }
                using (var brush = new SolidBrush(s.Color))
                    g.FillRectangle(brush, x, y + (lineHeight - swatch) / 2, swatch, swatch);
                TextRenderer.DrawText(g, s.Name, Font, new Point(x + swatch + 4, y), ForeColor);
                x += itemWidth;
            }
            return y + lineHeight;
        }

        private void DrawHover(Graphics g, float maxValue, int pad)
        {
            var x = TickToX(hoverTick);
            using (var pen = new Pen(SystemColors.GrayText) { DashStyle = DashStyle.Dot })
                g.DrawLine(pen, x, plot.Top, x, plot.Bottom);

            // tooltip box listing values at this tick, highest first
            var rows = players.Prepend(total)
                .Select(s => (s.Name, s.Color, Value: s.Values[hoverTick]))
                .ToList();
            var lines = new List<(string Text, Color Color)>
            {
                ($"{FormatTime(hoverTick * interval)} – {FormatTime((hoverTick + 1) * interval)}", ForeColor)
            };
            lines.AddRange(rows.Take(1).Concat(rows.Skip(1).OrderByDescending(r => r.Value))
                .Select(r => ($"{r.Name}: {FightUtils.FormatNum((long)r.Value)}", r.Color)));

            var lineHeight = Font.Height;
            var boxWidth = lines.Max(l => TextRenderer.MeasureText(l.Text, Font).Width) + pad * 2;
            var boxHeight = lines.Count * lineHeight + pad * 2;
            var boxX = x + pad;
            if (boxX + boxWidth > plot.Right)
                boxX = x - pad - boxWidth;
            var box = new Rectangle((int)boxX, plot.Top, boxWidth, boxHeight);

            using (var back = new SolidBrush(Color.FromArgb(235, SystemColors.Info)))
                g.FillRectangle(back, box);
            g.DrawRectangle(SystemPens.ControlDark, box);
            for (var i = 0; i < lines.Count; i++)
            {
                // the time header and total row use the default text color (the total's swatch color is too light to read)
                var color = i <= 1 ? SystemColors.InfoText : lines[i].Color;
                TextRenderer.DrawText(g, lines[i].Text, Font, new Point(box.Left + pad, box.Top + pad + i * lineHeight), color);
            }
        }

        private PointF[] ToPoints(float[] values, float maxValue)
        {
            var points = new PointF[values.Length];
            for (var i = 0; i < values.Length; i++)
                points[i] = new PointF(TickToX(i), ValueToY(values[i], maxValue));
            return points;
        }

        private float TickToX(int tick)
        {
            return ticks <= 1 ? plot.Left : plot.Left + plot.Width * tick / (float)(ticks - 1);
        }

        private float XToTick(int x)
        {
            return ticks <= 1 ? 0 : (x - plot.Left) * (ticks - 1) / (float)plot.Width;
        }

        private float ValueToY(float value, float maxValue)
        {
            return plot.Bottom - plot.Height * (maxValue > 0 ? value / maxValue : 0);
        }

        private static string FormatTime(int seconds)
        {
            return $"{seconds / 60}:{seconds % 60:00}";
        }

        /// <summary>
        /// Round up to a tidy multiple of a power of ten so the axis labels are easy to read.
        /// </summary>
        private static float NiceCeiling(float value)
        {
            if (value <= 0)
                return 1;
            var magnitude = (float)Math.Pow(10, Math.Floor(Math.Log10(value)));
            // steps chosen so that quarter gridlines also land on readable values
            foreach (var m in new[] { 1f, 1.2f, 1.6f, 2f, 2.4f, 3f, 4f, 5f, 6f, 8f, 10f })
                if (value <= m * magnitude)
                    return m * magnitude;
            return 10 * magnitude;
        }
    }
}
