using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Utils
{
    public static class PathManager
    {
        public static string GetFullPath(string? fileName = null, string[]? folders = null)
        {
            var fullPath = Directory.GetCurrentDirectory();

            if (folders != null)
            {
                foreach (var folder in folders)
                {
                    fullPath = Path.Combine(fullPath, folder);
                }
            }

            if (fileName != null)
            {
                fullPath = Path.Combine(fullPath, fileName);
            }

            return fullPath;
        }
    }
}
