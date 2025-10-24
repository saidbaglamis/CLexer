using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CLexer
{
    public static class KeywordsLoader
    {
        public static HashSet<string> Load(string path)
        {
            var set = new HashSet<string>();
            if (File.Exists(path))
            {
                foreach (var line in File.ReadAllLines(path))
                {
                    var w = line.Trim();
                    if (w.Length > 0) set.Add(w);
                }
            }
            return set;
        }
    }
}
