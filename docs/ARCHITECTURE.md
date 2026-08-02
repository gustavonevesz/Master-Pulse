# Arquitetura

## Visão geral

```text
Excel local ou Google Sheets
            ↓
Validação e normalização
            ↓
Classificação automática
            ↓
SHA-256 e deduplicação
            ↓
SQLite
            ↓
Indicadores e conteúdo autorizado
            ↓
Play Offline ou Play Player
```

## Componentes

- `MasterPulse.Domain`: entidades e contratos de negócio.
- `MasterPulse.Application`: casos de uso, classificação, hash e importação.
- `MasterPulse.Infrastructure`: fontes externas, Excel, EF Core e SQLite.
- `MasterPulse.Tests`: testes unitários, persistência e integração.
- `MasterHealth.Play.Offline`: pacote de mídia para pendrive.
- `MasterHealth.Play.Player`: player conectado por HDMI.

## Limites de privacidade

Nome e CPF entram apenas no objeto bruto transitório para detecção de dados pessoais. Eles não existem na entidade persistível. Comentários bloqueados têm seu texto descartado antes da persistência. Somente comentários publicados podem chegar às camadas de exibição.

## Fontes intercambiáveis

`ISurveyResponseSource` permite utilizar Excel no desenvolvimento e Google Sheets na produção sem alterar as regras de negócio.

## Formas de exibição

O Offline gera mídia estática e exige atualização manual do pendrive. O Player consome dados e playlists pela rede, mantém cache e atualiza as telas automaticamente.
