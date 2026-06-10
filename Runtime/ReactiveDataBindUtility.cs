using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Notteam.ReactiveDataBinder
{
    public static class ReactiveDataBindUtility
    {
        public static byte[] ObjectToByteArray(object obj)
        {
            if (obj == null)
                return null;

            var bf = new BinaryFormatter();
            var ms = new MemoryStream();

            bf.Serialize(ms, obj);

            return ms.ToArray();
        }
    }
}
