using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using RegvedInventoryDB.DAL;
using RegvedInventoryDB.Services;
using System;
using System.Collections.Generic;
using Xunit;

namespace RegvedInventoryDB.Tests.Services
{
    public class CategoryServiceTests
    {
        private static InventoryRepository CreateRepository()
        {
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(
                new Dictionary<string, string?> { ["ConnectionStrings:RegvedInventoryDB"] = "Server=localhost;Database=Test;Integrated Security=true;" }
            ).Build();
            return new InventoryRepository(configuration, NullLogger<InventoryRepository>.Instance);
        }

        [Fact]
        public void CategoryService_Constructor_ThrowsOnNullRepository()
        {
            var act = () => new CategoryService(null!, NullLogger<CategoryService>.Instance);
            act.Should().Throw<ArgumentNullException>().WithParameterName("repository");
        }

        [Fact]
        public void CategoryService_Constructor_ThrowsOnNullLogger()
        {
            var act = () => new CategoryService(CreateRepository(), null!);
            act.Should().Throw<ArgumentNullException>().WithParameterName("logger");
        }

        [Fact]
        public void CategoryService_Constructor_AcceptsValidDependencies()
        {
            var act = () => new CategoryService(CreateRepository(), NullLogger<CategoryService>.Instance);
            act.Should().NotThrow();
        }
    }
}
