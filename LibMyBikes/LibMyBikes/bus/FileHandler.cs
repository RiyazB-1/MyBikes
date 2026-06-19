using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using System.Xml;

namespace LibMyBikes.bus
{
    public class FileHandler
    {
        private static String binFilePath = @"../../data/bikes.bin";

        public static void WriteToSerializedFile(List<Bike> ListOfBikes)
        {
            FileStream fs = new FileStream(binFilePath, FileMode.OpenOrCreate, FileAccess.Write);
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(fs, ListOfBikes);
            fs.Close();
        }

        public static List<Bike> ReadFromSerializedFile()
        {
            List<Bike> tempBikesList = new List<Bike>();

            if (File.Exists(binFilePath))
            {
                FileStream fs = new FileStream(binFilePath, FileMode.Open, FileAccess.Read);
                BinaryFormatter bf = new BinaryFormatter();
                tempBikesList = (List<Bike>)bf.Deserialize(fs);
                fs.Close();
            }
            return tempBikesList;
        }
    }
}
