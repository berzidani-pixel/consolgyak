using Microsoft.VisualStudio.TestTools.UnitTesting;
using NASACLI_13B;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NASACLI_13B.Tests
{
    [TestClass()]
    public class KuldetesTests
    {

        [TestMethod()]
        [DataRow(2, 11000, "Magas")]
        [DataRow(5,20000, "Magas")]
        [DataRow(1, 17000, "Közepes")]
        [DataRow(1, 10000, "Alacsony")]
        public void KockazatiSzintTest(double koltseg, double tomeg, string expected)
        {
            Kuldetes k = new Kuldetes($"Apollo 11;1969;Hold;3;Igen;Első emberes holdraszállás;{koltseg};{tomeg}");
            string actual = k.KockazatiSzint();
            Assert.AreEqual(expected,actual);
        }
    }
}