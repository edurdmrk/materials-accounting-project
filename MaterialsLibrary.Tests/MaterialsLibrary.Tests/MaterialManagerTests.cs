using System;
using System.Collections.Generic;
using NUnit.Framework;
using MaterialsLibrary;
// Набор модульных тестов для проверки MaterialManager
namespace MaterialsLibrary.Tests
{
    [TestFixture]
    public class MaterialManagerTests
    {
        private MaterialManager manager;

        [SetUp]
        public void Setup()
        {
            manager = new MaterialManager();
        }

        [Test]
        public void AddMaterial_ShouldAddMaterialToCollection()
        {
            Material material = new Material(1, "Краска", "Химия", 50, "л", 10, "Склад А");

            manager.AddMaterial(material);
            List<Material> materials = manager.GetAllMaterials();

            Assert.AreEqual(1, materials.Count);
            Assert.AreEqual("Краска", materials[0].Name);
        }

        [Test]
        public void AddMaterial_WithDuplicateId_ShouldThrowException()
        {
            Material material1 = new Material(1, "Краска", "Химия", 50, "л", 10, "Склад А");
            Material material2 = new Material(1, "Растворитель", "Химия", 20, "л", 5, "Склад Б");

            manager.AddMaterial(material1);

            Assert.Throws<Exception>(() => manager.AddMaterial(material2));
        }

        [Test]
        public void FindMaterialById_ShouldReturnCorrectMaterial()
        {
            Material material = new Material(1, "Краска", "Химия", 50, "л", 10, "Склад А");
            manager.AddMaterial(material);

            Material found = manager.FindMaterialById(1);

            Assert.IsNotNull(found);
            Assert.AreEqual("Краска", found.Name);
        }

        [Test]
        public void RestockMaterial_ShouldIncreaseQuantity()
        {
            Material material = new Material(1, "Краска", "Химия", 50, "л", 10, "Склад А");
            manager.AddMaterial(material);

            manager.RestockMaterial(1, 15);

            Material updated = manager.FindMaterialById(1);
            Assert.AreEqual(65, updated.Quantity);
        }

        [Test]
        public void WriteOffMaterial_ShouldDecreaseQuantity()
        {
            Material material = new Material(1, "Краска", "Химия", 50, "л", 10, "Склад А");
            manager.AddMaterial(material);

            manager.WriteOffMaterial(1, 20);

            Material updated = manager.FindMaterialById(1);
            Assert.AreEqual(30, updated.Quantity);
        }

        [Test]
        public void WriteOffMaterial_WhenNotEnoughQuantity_ShouldThrowException()
        {
            Material material = new Material(1, "Краска", "Химия", 10, "л", 5, "Склад А");
            manager.AddMaterial(material);

            Assert.Throws<Exception>(() => manager.WriteOffMaterial(1, 20));
        }
    }
}