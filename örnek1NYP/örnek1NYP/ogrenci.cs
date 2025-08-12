using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace örnek1NYP
{
    internal class ogrenci
    {
        private string ogrNo,ad,soyad,sinif;
       

        public string OgrNo
        {
            get
            {
                return ogrNo;
            }
            set
            {
                ogrNo = value;
                if (ogrNo.Length == 10)
                {
                    ogrNo = value;
                    int hangiyil = int.Parse(ogrNo.Substring(0, 2));
                    sinif = (24 - hangiyil + 1).ToString();

                }
                else
                {
                    ogrNo="2211012001";
                    sinif = "3";
                }
            }
        }

        public string Ad
        {
            get
            {
                return ad;
            }
            set
            {
                ad = value;
            }
        }
        public string Soyad
        {
            get
            {
                return soyad;
            }
            set
            {
                soyad = value;
            }
        }
        public string Sinif
        {
            get
            {
                return sinif;
            }
            set
            {
                sinif = value;
            }
        }
    }
}
