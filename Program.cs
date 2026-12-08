// Configuração da aplicação e do Swagger
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Lista de livros em memória
var livros = new List<Livro>
{
    new(1, "Dom Casmurro", "Machado de Assis"),
    new(2, "O Cortiço", "Aluísio Azevedo")
};
var proximoId = 3;

// GET - listar todos os livros
app.MapGet("/livros", () => Results.Ok(livros));

// GET - buscar livro por ID
app.MapGet("/livros/{id:int}", (int id) =>
{
    var livro = livros.FirstOrDefault(l => l.Id == id);
    return livro is not null ? Results.Ok(livro) : Results.NotFound();
});

//POST - cadastrar um livro
app.MapPost("/livros", (LivroDados dados) =>
{
    var livro = new Livro(proximoId++, dados.Titulo, dados.Autor);
    livros.Add(livro);
    return Results.Created($"/livros/{livro.Id}", livro);
});

//PUT - atualizar um livro
app.MapPut("/livros/{id}", (int id, LivroDados dados) =>
{
    var indice = livros.FindIndex(l => l.Id == id);
    if (indice == -1) return Results.NotFound();
    livros[indice] = new Livro(id, dados.Titulo, dados.Autor);
    return Results.Ok(livros[indice]);
    
});

//DELETE - remover um livro
app.MapDelete("/livros/{id}", (int id) =>
{
    var indice = livros.FindIndex(l => l.Id == id);
    if (indice == -1) return Results.NotFound();
    livros.RemoveAt(indice);
    return Results.NoContent();
});

    















app.Run();
record Livro(int Id, string Titulo, string Autor);
record LivroDados(string Titulo, string Autor);