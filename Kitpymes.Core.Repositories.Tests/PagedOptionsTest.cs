// -----------------------------------------------------------------------
// <copyright file="PagedOptionsTest.cs" company="Kitpymes">
// Copyright (c) Kitpymes. All rights reserved.
// Licensed under the MIT license. See LICENSE file in the project docs folder for full license information.
// </copyright>
// -----------------------------------------------------------------------

namespace Kitpymes.Core.Repositories.Tests;

using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class PagedOptionsTest
{
    [TestMethod]
    public void Por_defecto_primera_pagina_de_20_sin_orden_y_descendente()
    {
        var options = new PagedOptions();

        Assert.AreEqual(1, options.Index);
        Assert.AreEqual(20, options.Size);
        Assert.IsNull(options.Properties);
        Assert.IsFalse(options.Ascending);
    }

    [TestMethod]
    public void Guarda_lo_que_se_le_da()
    {
        var options = new PagedOptions { Index = 3, Size = 50, Properties = "lastname.firstname", Ascending = true };

        Assert.AreEqual(3, options.Index);
        Assert.AreEqual(50, options.Size);
        Assert.AreEqual("lastname.firstname", options.Properties);
        Assert.IsTrue(options.Ascending);
    }
}
