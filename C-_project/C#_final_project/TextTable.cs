using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace C__final_project
{
    /// <summary>
    /// Reads and writes rows of text with a separator between the cells.
    /// Files are UTF-8, so Arabic text opens correctly in Notepad and Excel.
    /// </summary>
    public static class TextTable
    {
        public static List<string[]> Read(string path, char separator)
        {
            string text = File.ReadAllText(path, Encoding.UTF8);
            List<string[]> rows = new List<string[]>();
            List<string> row = new List<string>();
            StringBuilder cell = new StringBuilder();
            bool quoted = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (quoted)
                {
                    if (c != '"')
                    {
                        cell.Append(c);
                    }
                    else if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        cell.Append('"');
                        i++;
                    }
                    else
                    {
                        quoted = false;
                    }
                }
                else if (c == '"')
                {
                    quoted = true;
                }
                else if (c == separator)
                {
                    row.Add(cell.ToString());
                    cell.Clear();
                }
                else if (c == '\n')
                {
                    AddRow(rows, row, cell);
                }
                else if (c != '\r')
                {
                    cell.Append(c);
                }
            }

            AddRow(rows, row, cell);
            return rows;
        }

        public static void Write(string path, IEnumerable<string[]> rows, string separator)
        {
            File.WriteAllLines(
                path,
                rows.Select(row => string.Join(separator, row.Select(cell => Escape(cell, separator)))),
                new UTF8Encoding(true));
        }

        private static void AddRow(List<string[]> rows, List<string> row, StringBuilder cell)
        {
            if (row.Count > 0 || cell.Length > 0)
            {
                row.Add(cell.ToString());
                rows.Add(row.ToArray());
            }
            row.Clear();
            cell.Clear();
        }

        private static string Escape(string cell, string separator)
        {
            bool needsQuotes = cell.Contains(separator) || cell.IndexOfAny(new[] { '"', '\r', '\n' }) >= 0;
            return needsQuotes ? "\"" + cell.Replace("\"", "\"\"") + "\"" : cell;
        }
    }
}
