using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingSessionSystem.Repository.Helpers
{
    public class Update
    {
        public Dictionary<string, object> Fields { get; } = new Dictionary<string, object>();

        public Update AddField(string field, object value)
        {
            if (value != null)
            {
                Fields[field] = value;
            }
            return this;
        }
    }
}
