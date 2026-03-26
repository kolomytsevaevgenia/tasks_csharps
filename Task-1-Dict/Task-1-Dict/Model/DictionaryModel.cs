using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_Dict
{
    public class DictionaryModel
    {
        public string Key { get; set; }
        public string Value { get; set; }

        public DictionaryModel(string key, string value)
        {
            Key = key;
            Value = value;
        }

    }
}
