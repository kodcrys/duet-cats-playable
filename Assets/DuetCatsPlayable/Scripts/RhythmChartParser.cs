using System.Collections.Generic;
using System.Globalization;

namespace DuetCatsPlayable {
    public static class RhythmChartParser {
        public static RhythmMidiNote[] ParseOrdered(string json) {
            var notes = new List<RhythmMidiNote>();
            string[] records = json.Split(new[] { '{', '}' });
            for (int recordIndex = 0; recordIndex < records.Length; recordIndex++) {
                string record = records[recordIndex].Trim();
                if (string.IsNullOrEmpty(record)) {
                    continue;
                }

                var note = new RhythmMidiNote();
                bool hasId = false;
                string[] fields = record.Split(',');
                for (int fieldIndex = 0; fieldIndex < fields.Length; fieldIndex++) {
                    string[] pair = fields[fieldIndex].Split(':');
                    if (pair.Length != 2) {
                        continue;
                    }

                    string key = pair[0].Replace("\"", string.Empty).Trim();
                    string value = pair[1].Trim();

                    switch (key) {
                        case "id":
                            note.id = int.Parse(value, CultureInfo.InvariantCulture);
                            hasId = true;
                            break;
                        case "n":
                            note.n = int.Parse(value, CultureInfo.InvariantCulture);
                            break;
                        case "v":
                            note.v = int.Parse(value, CultureInfo.InvariantCulture);
                            break;
                        case "pid":
                            note.pid = int.Parse(value, CultureInfo.InvariantCulture);
                            break;
                        case "ta":
                            note.ta = float.Parse(value, CultureInfo.InvariantCulture);
                            break;
                        case "ts":
                            note.ts = float.Parse(value, CultureInfo.InvariantCulture);
                            break;
                        case "d":
                            note.d = float.Parse(value, CultureInfo.InvariantCulture);
                            break;
                    }
                }

                if (hasId) {
                    notes.Add(note);
                }
            }

            notes.Sort(CompareByArrivalTime);
            return notes.ToArray();
        }

        private static int CompareByArrivalTime(RhythmMidiNote left, RhythmMidiNote right) {
            return left.ta.CompareTo(right.ta);
        }
    }
}
