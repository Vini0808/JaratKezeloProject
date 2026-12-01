using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProject.Tests
{
    [TestFixture]
    internal class Test
    {
        JaratKezelo j;

        [SetUp]
        public void SetUp()
        {
            j = new JaratKezelo();
        }

        [Test]
        public void SikeresFelvetel()
        {
            Assert.That(() => j.UjJarat("AA-12", "BUD", "Dunakeszi", new DateTime(2026, 12, 8, 10, 30, 0)),
                Throws.Nothing
            );
        }

        [Test]
        public void EgyediAzonosito()
        {
            j.UjJarat("AA-12", "BUD", "Dunakeszi", new DateTime(2026, 12, 8, 10, 30, 0));

            Assert.That(
                () => j.UjJarat("AA-12", "BUD", "Berlin", new DateTime(2026, 12, 8, 10, 30, 0)), 
                Throws.TypeOf<InvalidOperationException>());
        }
    }
}
