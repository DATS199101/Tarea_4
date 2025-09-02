using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Asegurar que la base de datos se cree
    context.Database.EnsureCreated();

    // Solo sembrar datos si no existen
    if (!context.Recetas.Any())
    {
        var receta1 = new Receta
        {
            Nombre = "Pasta Carbonara",
            Descripcion = "Deliciosa pasta italiana con huevo y panceta",
            TiempoPreparacion = 25,
            Dificultad = "Media",
            Ingredientes = new List<Ingrediente>
            {
                new Ingrediente { Nombre = "Espaguetis", Cantidad = 400, Unidad = "g", Calorias = 1400 },
                new Ingrediente { Nombre = "Panceta", Cantidad = 200, Unidad = "g", Calorias = 800 },
                new Ingrediente { Nombre = "Huevos", Cantidad = 4, Unidad = "un", Calorias = 280 },
                new Ingrediente { Nombre = "Queso Parmesano", Cantidad = 100, Unidad = "g", Calorias = 430 }
            }
        };

        var receta2 = new Receta
        {
            Nombre = "Ensalada César",
            Descripcion = "Ensalada fresca con pollo, queso y aderezo especial",
            TiempoPreparacion = 15,
            Dificultad = "Fácil",
            Ingredientes = new List<Ingrediente>
            {
                new Ingrediente { Nombre = "Lechuga Romana", Cantidad = 300, Unidad = "g", Calorias = 60 },
                new Ingrediente { Nombre = "Pechuga de Pollo", Cantidad = 200, Unidad = "g", Calorias = 330 },
                new Ingrediente { Nombre = "Queso Parmesano", Cantidad = 50, Unidad = "g", Calorias = 215 },
                new Ingrediente { Nombre = "Crutones", Cantidad = 100, Unidad = "g", Calorias = 400 },
                new Ingrediente { Nombre = "Aderezo César", Cantidad = 50, Unidad = "ml", Calorias = 250 }
            }
        };

        context.Recetas.AddRange(receta1, receta2);
        context.SaveChanges();
    }
}