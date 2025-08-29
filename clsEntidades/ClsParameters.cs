using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clsEntidades
{
    public class ClsParameters
    {

        public class clsParam
        {
            public String? paramName;
            public SqlDbType paramType;
            public Int32 paramLenght;
            public ParameterDirection paramDirection;
            public String? paramValue;
            public Byte[]? paramValueImage;
        }

        public static clsParam clsParamArray(String paramName, SqlDbType paramType, Int32 paramLenght, ParameterDirection paramDirection, String paramValue)
        {
            clsParam newArrayDatos = new clsParam();
            newArrayDatos.paramName = paramName;
            newArrayDatos.paramType = paramType;
            newArrayDatos.paramLenght = paramLenght;
            newArrayDatos.paramDirection = paramDirection;
            newArrayDatos.paramValue = paramValue;
            return newArrayDatos;
        }

        public static clsParam clsParamArrayImage(String paramName, SqlDbType paramType, Int32 paramLenght, ParameterDirection paramDirection, Byte[] paramValue)
        {
            clsParam newArrayDatos = new clsParam();
            newArrayDatos.paramName = paramName;
            newArrayDatos.paramType = paramType;
            newArrayDatos.paramLenght = paramLenght;
            newArrayDatos.paramDirection = paramDirection;
            newArrayDatos.paramValueImage = paramValue;
            return newArrayDatos;
        }

    }
}
