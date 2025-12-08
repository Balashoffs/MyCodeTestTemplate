using System.IO;
 
namespace MyCodeTestTemplate
{
    public class Utils
    {
        /// <summary>
        /// Utility method to get models from local folder rather than an absolute path
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public static string GetTestModel(string filename)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "..", "..", "rvt", filename);
            return path;

        }
    }
}