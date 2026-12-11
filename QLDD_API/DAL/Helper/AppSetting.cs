using System;
using System.Collections.Generic;
using System.Text;

namespace Helper
{
    public class AppSetting
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int ExpireMinutes { get; set; }
    }
}
