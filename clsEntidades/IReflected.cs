//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace clsEntidades
{

    public interface IReflected
    {
        object GetPropertyValue(string propertyName);
        bool SetPropertyValue(string propertyName, object value);
        bool SetAttributeValue(string attributeName, object value);
        string SerializeObject();
        string SerializeObject(object pObject);
        object DeserializeObject(string pXmlizedString);
        object DeserializeObject(string pXmlizedString, Type t);
        Entity ShallowCopy();
        Entity DeepCopy();
        void Format();
    }

}