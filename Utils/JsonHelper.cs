using System;
using System.Collections.Generic;
using System.Text;

namespace ValheimClientLogger.Utils
{
    /// <summary>
    /// Helper simples para serializar dicionários para JSON
    /// Evita dependência do Newtonsoft.Json
    /// </summary>
    public static class JsonHelper
    {
        public static string Serialize(Dictionary<string, object> dict)
        {
            if (dict == null)
                return "null";

            var sb = new StringBuilder();
            sb.Append("{");

            bool first = true;
            foreach (var kvp in dict)
            {
                if (!first)
                    sb.Append(",");

                sb.Append("\"");
                sb.Append(EscapeString(kvp.Key));
                sb.Append("\":");
                sb.Append(SerializeValue(kvp.Value));

                first = false;
            }

            sb.Append("}");
            return sb.ToString();
        }

        private static string SerializeValue(object value)
        {
            if (value == null)
                return "null";

            if (value is string str)
            {
                return "\"" + EscapeString(str) + "\"";
            }

            if (value is bool b)
            {
                return b ? "true" : "false";
            }

            if (value is int || value is long || value is float || value is double)
            {
                return value.ToString().Replace(",", ".");
            }

            if (value is Dictionary<string, object> dict)
            {
                return Serialize(dict);
            }

            // Fallback para ToString
            return "\"" + EscapeString(value.ToString()) + "\"";
        }

        private static string EscapeString(string str)
        {
            if (string.IsNullOrEmpty(str))
                return "";

            return str
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\n", "\\n")
                .Replace("\r", "\\r")
                .Replace("\t", "\\t");
        }
    }
}
