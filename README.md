# Master Pulse

Painel de Experiência do Paciente da Master Health.

## Estado atual

Primeira etapa do projeto: domínio, normalização de português e classificação determinística e conservadora de comentários. Esta etapa não acessa Google Sheets, Excel, banco de dados ou serviços externos.

## Projetos

- `MasterPulse.Domain`: entidades e contratos de regras de negócio.
- `MasterPulse.Application`: normalizador, opções e pipeline de classificação.
- `MasterPulse.Tests`: testes automatizados dos critérios obrigatórios.

## Executar os testes

```sh
dotnet test MasterPulse.slnx
```

Dados de paciente e CPF não fazem parte da entidade persistível e não devem ser registrados em logs.
