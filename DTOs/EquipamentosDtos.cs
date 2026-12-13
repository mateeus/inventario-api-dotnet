namespace InventarioApi.DTOs;

// O que o cliente envia para criar ou atualizar
public record EquipamentoRequest(
    string Patrimonio,
    string Modelo,
    string Responsavel,
    bool EmUso
);

// O que a API devolve na resposta
public record EquipamentoResponse(
    int Id,
    string Patrimonio,
    string Modelo,
    string Responsavel,
    bool EmUso,
    DateTime DataCadastro
);