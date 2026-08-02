# Master Health Play Player

Plataforma conectada para transformar qualquer televisão com HDMI em um canal interno da Master Health.

A televisão funcionará como monitor; um mini PC ou player dedicado executará o sistema.

## Visão

```text
Master Health Play
├── Master Pulse
├── Projetos médicos
├── Campanhas
├── Comunicados
└── Conteúdos por setor
```

## Arquitetura prevista

```text
Google Sheets e portal de conteúdo
               ↓
Servidor Master Health Play
               ↓
API, playlists e mídia
               ↓
Player conectado à rede
               ↓ HDMI
            Televisão
```

## Recursos planejados

- tela cheia e inicialização automática;
- atualização sem intervenção humana;
- SignalR e consulta periódica de segurança;
- cache da última playlist e operação temporária offline;
- recuperação após falhas;
- identificação e diagnóstico de cada tela;
- programação por setor, data e horário;
- projetos médicos, campanhas e conteúdo institucional.

O Master Pulse será alimentado automaticamente. Conteúdo institucional terá envio e autorização próprios, sem criar aprovação manual para comentários de pacientes.

## Equipamentos possíveis

- mini PC Windows em modo quiosque;
- player Android gerenciável;
- Raspberry Pi preparado para sinalização;
- equipamento corporativo com navegador e HDMI.

## Segurança

- o player recebe somente o necessário para exibição;
- nome e CPF nunca são enviados;
- dispositivos possuem acesso de leitura;
- produção utiliza HTTPS;
- credenciais administrativas não ficam na televisão.

## Comparação

| Recurso | Offline | Player |
|---|---:|---:|
| Atualização automática | Não | Sim |
| SignalR | Não | Sim |
| Diagnóstico remoto | Não | Sim |
| Conteúdo por setor | Pacotes separados | Centralizado |
| Troca manual | Sim | Não |

## Etapas

1. Criar API e endpoints.
2. Desenvolver a página Full HD.
3. Implementar playlists.
4. Adicionar SignalR, consulta periódica e cache.
5. Configurar modo quiosque e inicialização automática.
6. Adicionar diagnóstico dos dispositivos.
7. Validar em equipamento HDMI real.
8. Documentar instalação e recuperação.

## Conclusão esperada

O equipamento deverá ligar, abrir o painel sozinho, receber conteúdo novo, manter a última playlist durante falhas e recuperar-se sem ação do funcionário.

## Estado atual

Planejado. Será implementado depois da entrega Offline estar validada.
