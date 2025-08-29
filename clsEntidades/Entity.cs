using System;
using System.Reflection;
//using System.Collections.Generic;
//using System.Linq;
using System.Text;
//using System.Text.Json.Serialization;
//using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace clsEntidades
{
    [Serializable]
    public class Entity : IReflected
    {

        public Entity()
        {
            // SeleccionGrafica = false;
        }

        public String ErrorMessage { get; set; }
        public String DominioPeticion { get; set; }
        public Boolean SeleccionGrafica { get; set; }



        #region Funciones

        public object GetPropertyValue(string propertyName)
        {
            PropertyInfo[] pInfo = this.GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            foreach (PropertyInfo property in pInfo)
            {
                if (property.Name.Equals(propertyName, StringComparison.CurrentCultureIgnoreCase))
                {
                    if (property.PropertyType.Name == "List`1")
                    {
                        return null;
                    }
                    else
                    {
                        return property.GetValue(this, null);
                    }
                }
            }
            return null;
        }

        public bool SetPropertyValue(string PropiedadName, object value)
        {
            if (value == null) return false;

            try
            {
                PropertyInfo[] pInfo = this.GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty | BindingFlags.Static | BindingFlags.FlattenHierarchy);
                foreach (PropertyInfo property in pInfo)
                {
                    if (property.Name.Equals(PropiedadName, StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (property.PropertyType.Name == "List`1")
                        {
                            //property.SetValue(this, value, null);
                            //property = value;
                            continue;
                        }
                        else if (property.PropertyType.Name == "Byte[]")
                            property.SetValue(this, value, null);
                        else if (property.PropertyType.FullName.Contains(value.GetType().FullName) || value.GetType().FullName.Contains(property.PropertyType.FullName))
                            property.SetValue(this, value, null);
                        else
                            property.SetValue(this, Convert.ChangeType(value, property.PropertyType), null);
                        return true;
                    }
                }
            }
            catch (Exception err)
            {
                string strError = err.Message;
            }
            return false;
        }

        public bool SetAttributeValue(string attributeName, object value)
        {
            if (value == null) return false;

            PropertyInfo[] pInfo = this.GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty | BindingFlags.Static | BindingFlags.FlattenHierarchy);

            foreach (PropertyInfo property in pInfo)
            {
                if (property.PropertyType.Name == "List`1")
                    continue;
                //  Recorremos los atributos para la propiedad
                foreach (ClsColumn oColumn in property.GetCustomAttributes(typeof(ClsColumn), false))
                {
                    //  Seteamos el valor de la entidad a la trama
                    if (oColumn.Name.Equals(attributeName, StringComparison.InvariantCultureIgnoreCase))
                    {
                        if (property.PropertyType.Name == "Byte[]")
                            property.SetValue(this, Convert.FromBase64String((string)value), null);
                        else if (property.PropertyType.FullName.Equals(value.GetType().FullName, StringComparison.InvariantCultureIgnoreCase))
                            property.SetValue(this, value, null);
                        return true;
                    }
                }
            }
            return false;
        }

        public void SerializeObject(String PathFile)
        {
            SetFile(PathFile, this.SerializeObject());
        }

        public String SerializeObject()
        {
            return this.SerializeObject(this);
        }

        public String SerializeObject(Object pObject)
        {
            try
            {
                String XmlizedString = null;
                MemoryStream memoryStream = new MemoryStream();
                Type t = pObject.GetType();
                XmlSerializer xs = new XmlSerializer(t);
                XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
                xs.Serialize(xmlTextWriter, pObject);
                memoryStream = (MemoryStream)xmlTextWriter.BaseStream;
                XmlizedString = UTF8ByteArrayToString(memoryStream.ToArray());
                memoryStream.Dispose();
                return XmlizedString;
            }
            catch (Exception e) { System.Console.WriteLine(e); return null; }
        }

        public Object DeserializeObject(String PathFile)
        {
            return this.DeserializeObject(GetFile(PathFile), this.GetType());
        }

        public Object DeserializeObject(String pXmlizedString, Type t)
        {
            XmlSerializer xs = new XmlSerializer(t);
            using (MemoryStream memoryStream = new MemoryStream(StringToUTF8ByteArray(pXmlizedString)))
            {
                XmlTextWriter xmlTextWriter = new XmlTextWriter(memoryStream, Encoding.UTF8);
                return xs.Deserialize(memoryStream);
            }
        }

        public Entity ShallowCopy()
        {
            return (Entity)this.MemberwiseClone();
        }

        public Entity DeepCopy()
        {
            PropertyInfo[] pInfo = this.GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty);
            Type t = this.GetType();
            Entity o = (Entity)this.ShallowCopy();
            foreach (PropertyInfo property in pInfo)
                o.SetPropertyValue(property.Name, GetPropertyValue(property.Name));

            return o;
        }

        public void Format()
        {
            PropertyInfo[] pInfo = this.GetType().GetProperties(
                BindingFlags.DeclaredOnly |
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.SetProperty);

            foreach (PropertyInfo p in pInfo)
            {
                try
                {
                    char[] spaces = { ' ' };
                    object[] mAttributes = p.GetCustomAttributes(typeof(ClsInfo), false);

                    if (mAttributes.Length > 0)
                    {
                        ClsInfo oInfo = (ClsInfo)mAttributes[0];
                        Object value = p.GetValue(this, null);

                        switch (p.PropertyType.FullName)
                        {

                            case "System.String":
                                String cadena;
                                if (value == null) value = String.Empty;
                                cadena = value.ToString();

                                if (oInfo.NoLeadingSpaces)
                                {
                                    cadena = cadena.Trim();
                                }

                                if (oInfo.Length > 0)
                                {
                                    if (cadena.Length > (int)oInfo.Length)
                                        cadena = cadena.Substring(0, (int)oInfo.Length);
                                }

                                if (oInfo.CompleteWith >= (char)32)
                                {
                                    cadena = cadena.PadRight((int)oInfo.Length, oInfo.CompleteWith);
                                }
                                p.SetValue(this, cadena, null);
                                break;

                            case "System.Int32":
                                if (value == null) value = 0;
                                Int32 oInt32 = (Int32)value;
                                if (oInfo.Max != 0)
                                    if (oInt32 > oInfo.Max) oInt32 = (Int32)oInfo.Max;
                                if (oInfo.Min != 0)
                                    if (oInt32 < oInfo.Min) oInt32 = (Int32)oInfo.Min;
                                p.SetValue(this, oInt32, null);
                                break;

                            case "System.Int64":
                                if (value == null) value = 0;
                                Int64 oInt64 = (Int64)value;
                                if (oInfo.Max != 0)
                                    if (oInt64 > oInfo.Max) oInt64 = (Int64)oInfo.Max;
                                if (oInfo.Min != 0)
                                    if (oInt64 < oInfo.Min) oInt64 = (Int64)oInfo.Min;
                                p.SetValue(this, oInt64, null);
                                break;


                            case "System.Decimal":
                                {
                                    if (value == null) value = 0;
                                    Decimal oDecimal = (Decimal)value;

                                    if (oInfo.LongitudMantisa != 0)
                                        oDecimal = Decimal.Parse(oDecimal.ToString("n" + oInfo.LongitudMantisa.ToString()));

                                    if (oInfo.Max != 0)
                                        if (oDecimal > oInfo.Max) oDecimal = (Decimal)oInfo.Max;
                                    if (oInfo.Min != 0)
                                        if (oDecimal < oInfo.Min) oDecimal = (Decimal)oInfo.Min;
                                    p.SetValue(this, oDecimal, null);
                                }
                                break;

                            case "System.Double":
                                {
                                    if (value == null) value = 0;
                                    Double oDecimal = (Double)value;

                                    if (oInfo.LongitudMantisa != 0)
                                        oDecimal = Double.Parse(oDecimal.ToString("n" + oInfo.LongitudMantisa.ToString()));

                                    if (oInfo.Max != 0)
                                        if (oDecimal > oInfo.Max) oDecimal = (Double)oInfo.Max;
                                    if (oInfo.Min != 0)
                                        if (oDecimal < oInfo.Min) oDecimal = (Double)oInfo.Min;
                                    p.SetValue(this, oDecimal, null);
                                }
                                break;


                            case "System.Float":
                                {
                                    if (value == null) value = 0;
                                    float oDecimal = (float)value;

                                    if (oInfo.LongitudMantisa != 0)

                                        oDecimal = float.Parse(oDecimal.ToString("n" + oInfo.LongitudMantisa.ToString()));

                                    if (oInfo.Max != 0)
                                        if (oDecimal > oInfo.Max) oDecimal = (float)oInfo.Max;
                                    if (oInfo.Min != 0)
                                        if (oDecimal < oInfo.Min) oDecimal = (float)oInfo.Min;
                                    p.SetValue(this, oDecimal, null);
                                }
                                break;

                            default:
                                break;
                        }
                    }
                }
                catch (Exception e)
                {
                    string strError = e.Message;
                }
                finally
                {
                }
            }
        }



        public void CopyToMe(Entity E)
        {
            PropertyInfo[] pInfo = this.GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty);
            foreach (PropertyInfo property in pInfo)
            {
                if (property.GetSetMethod() != null) this.SetPropertyValue(property.Name, E.GetPropertyValue(property.Name));
            }
        }



        //public static bool ExistFile(string Path)
        //{
        //    return File.Exists(Path);
        //}

        //public void SetFile(string Path, string Data)
        //{
        //    FileStream fs = File.Create(Path);
        //    byte[] b = System.Text.Encoding.UTF8.GetBytes(Data);
        //    fs.Write(b, 0, b.Length);
        //    fs.Close();
        //}

        //public string GetFile(string Path)
        //{
        //    using (StreamReader sr = new StreamReader(Path))
        //    {
        //        string data = sr.ReadToEnd();
        //        sr.Close();
        //        return data;
        //    }
        //}

        //public static void DeleteFile(string Path)
        //{
        //    if (ExistFile(Path))
        //        File.Delete(Path);
        //}

        //public static byte[] LoadImagen(string prmFilePath)
        //{
        //    if (System.IO.File.Exists(prmFilePath) == false) return null;

        //    FileStream stream = new FileStream(prmFilePath, FileMode.Open, FileAccess.Read);
        //    BinaryReader reader = new BinaryReader(stream);

        //    byte[] photo = reader.ReadBytes((int)stream.Length);
        //    reader.Close();
        //    stream.Close();

        //    return photo;
        //}

        #endregion

        public T Copy<T>(T oT) where T : Entity
        {
            PropertyInfo[] pInfo2 = oT.GetType().GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.SetProperty);

            foreach (PropertyInfo p2 in pInfo2)
                this.SetPropertyValue(p2.Name, oT.GetPropertyValue(p2.Name));

            return (T)this;
        }

        private static String UTF8ByteArrayToString(Byte[] characters)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            String constructedString = encoding.GetString(characters);
            return constructedString;
        }

        private static Byte[] StringToUTF8ByteArray(String pXmlString)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            Byte[] byteArray = encoding.GetBytes(pXmlString);
            return byteArray;
        }

        public static bool ExistFile(string Path)
        {
            return File.Exists(Path);
        }

        public void SetFile(string Path, string Data)
        {
            FileStream fs = File.Create(Path);
            byte[] b = System.Text.Encoding.UTF8.GetBytes(Data);
            fs.Write(b, 0, b.Length);
            fs.Close();
        }

        public string GetFile(string Path)
        {
            using (StreamReader sr = new StreamReader(Path))
            {
                string data = sr.ReadToEnd();
                sr.Close();
                return data;
            }
        }

        public static void DeleteFile(string Path)
        {
            if (ExistFile(Path))
                File.Delete(Path);
        }

        public string HTMLEncodeSpecialChars(string text)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            int i = 0;

            if (text != null)
                foreach (char c in text)
                {
                    i = 0;
                    if (c == '"') { sb.Append('-'); i = 1; }
                    if (c == '<') { sb.Append('-'); i = 1; }
                    if (c == '>') { sb.Append('-'); i = 1; }
                    if (c == '=') { sb.Append('-'); i = 1; }
                    if (c == '/') { sb.Append('|'); i = 1; }
                    if (i == 0) sb.Append(c);
                }
            return sb.ToString();
        }

    }

}