using InventarioApi.Data;
using InventarioApi.DTOs;
using InventarioApi.Models;
using Microsoft.EntityFrameworkCore;

namespace InventarioApi.Endpoints;

public static class EquipamentoEndpoints
{
    public static void MapEquipamentoEndpoints(this WebApplication app)
    {
        var grupo = app.MapGroup("/equipamentos").WithTags("Equipamentos");

        // CREATE
        grupo.MapPost("/", async (EquipamentoRequest req, AppDbContext db) =>
        {
            var novo = new Equipamento
            {
                Patrimonio = req.Patrimonio,
                Modelo = req.Modelo,
                Responsavel = req.Responsavel,
                EmUso = req.EmUso
            };

            db.Equipamentos.Add(novo);
            await db.SaveChangesAsync();

            var resposta = new EquipamentoResponse(
                novo.Id, novo.Patrimonio, novo.Modelo, novo.Responsavel, novo.EmUso, novo.DataCadastro);

            return Results.Created($"/equipamentos/{novo.Id}", resposta);
        });

        // READ (Todos)
        grupo.MapGet("/", async (AppDbContext db) =>
        {
            return await db.Equipamentos
                .Select(e => new EquipamentoResponse(
                    e.Id, e.Patrimonio, e.Modelo, e.Responsavel, e.EmUso, e.DataCadastro))
                .ToListAsync();
        });

        // READ (Por ID)
        grupo.MapGet("/{id:int}", async (int id, AppDbContext db) =>
        {
            var e = await db.Equipamentos.FindAsync(id);
            if (e is null) return Results.NotFound("Equipamento não encontrado.");

            return Results.Ok(new EquipamentoResponse(
                e.Id, e.Patrimonio, e.Modelo, e.Responsavel, e.EmUso, e.DataCadastro));
        });

        // UPDATE
        grupo.MapPut("/{id:int}", async (int id, EquipamentoRequest req, AppDbContext db) =>
        {
            var item = await db.Equipamentos.FindAsync(id);
            if (item is null) return Results.NotFound("Equipamento não encontrado.");

            item.Patrimonio = req.Patrimonio;
            item.Modelo = req.Modelo;
            item.Responsavel = req.Responsavel;
            item.EmUso = req.EmUso;

            await db.SaveChangesAsync();

            return Results.Ok(new EquipamentoResponse(
                item.Id, item.Patrimonio, item.Modelo, item.Responsavel, item.EmUso, item.DataCadastro));
        });

        // DELETE
        grupo.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
        {
            var item = await db.Equipamentos.FindAsync(id);
            if (item is null) return Results.NotFound("Equipamento não encontrado.");

            db.Equipamentos.Remove(item);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}