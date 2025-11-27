using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TecanBio200Pro.Utils
{
    public static class Tools
    {
        public static string GetParamStr<T>(T entity, string con = "=", string chars = "&") where T : new()
        {
            if (entity == null) entity = new T();
            var sb = new StringBuilder();
            var type = typeof(T);
            var pi = type.GetProperties();
            var tt = pi.OrderBy(t => t.Name);
            foreach (var item in tt)
            {
                if (item.GetValue(entity, null) == null || item.GetValue(entity, null).ToString() == "" || item.Name.ToLower() == "mask") continue;
                if (item.PropertyType.FullName == typeof(List<string>).FullName)
                {
                    sb.Append(item.Name + con);
                    var list = (List<string>)item.GetValue(entity, null);
                    foreach (var v in list)
                    {
                        sb.Append(v + chars);
                    }
                    //sb.Append(item.Name + con + item.GetValue(entity, null) + chars);
                }
                else
                {
                    sb.Append(item.Name + con + item.GetValue(entity, null) + chars);
                }

                //sb.Append(item.Name + con + item.GetValue(entity, null) + chars);
            }

            return sb.ToString();
        }
    }
}
