# Master Health Play Offline

Primeira entrega visual do Master Health Play, destinada a televisões que reproduzem conteúdo diretamente por pendrive. A atualização será feita por um aplicativo no computador, sem arrastar arquivos manualmente.

## Objetivo

Gerar uma apresentação Full HD de qualidade, simples de instalar e adequada a TVs que não possuem navegador, aplicativo ou rede confiável. A televisão reproduz mídia pronta; toda importação e classificação ocorre antes da geração.

## Fluxo

```text
Planilha → Master Pulse → Indicadores → Gerador Offline
                                              ↓
                         Atualizador USB → Pendrive → TV
```

## Componentes

- **Gerador Offline:** aplicativo C# que transforma um `DashboardSnapshot` autorizado em telas JPEG Full HD, imagem de contingência e manifesto verificado.
- **Atualizador USB:** aplicativo Windows planejado para detectar um pendrive preparado, mostrar seu estado e executar a atualização com validação.
- **Perfil de TV:** configuração a documentar para cada modelo testado, incluindo formato do pendrive, codec, resolução, repetição e forma de iniciar a reprodução.

## Identidade visual

A logo oficial está em `assets/brand/master-health-logo.png`. O primeiro layout utilizará a versão clara sobre fundo escuro, preservando transparência e proporção. Como o arquivo recebido possui 200 × 200 pixels, a marca será mantida próxima do tamanho original no Full HD para evitar perda de definição.

O padrão inicial usa fundo azul-petróleo muito escuro, superfícies em petróleo, textos brancos, textos secundários azul-acinzentados e realce turquesa. As telas preservam margens amplas, alto contraste, números grandes e no máximo dois comentários por vez para leitura à distância.

## Conteúdo previsto

- total de avaliações;
- médias de enfermagem e atendimento médico;
- percentual de notas altas;
- evolução da satisfação;
- comentários positivos aprovados automaticamente;
- identidade visual e data da geração.

## Saída atual

```text
output/
├── slide-01-overview.jpg
├── slide-02-trend.jpg
├── slide-03-comments.jpg
├── fallback.jpg
└── manifest.json
```

Todas as imagens são geradas em 1920 × 1080. O manifesto registra versão, dimensões, tamanho, finalidade, duração sugerida de 12 segundos e SHA-256 de cada arquivo. O MP4 será acrescentado somente depois dos testes reais definirem codec e perfil compatíveis.

## Executar o gerador

```sh
dotnet run --project displays/MasterHealth.Play.Offline/src/MasterHealth.Play.Offline.Generator -- \
  --snapshot displays/MasterHealth.Play.Offline/examples/demo-snapshot.json \
  --output displays/MasterHealth.Play.Offline/output/demo
```

O exemplo contém somente números e comentários fictícios. As imagens de revisão ficam em `examples/preview/`.

## Executar os testes do Offline

```sh
dotnet test displays/MasterHealth.Play.Offline/tests/MasterHealth.Play.Offline.Generator.Tests
```

## Atualização

1. Importar a planilha.
2. Gerar um novo pacote.
3. Conferir versão e data.
4. Inserir no computador um pendrive preparado para o Master Health Play.
5. O Atualizador USB reconhece e valida o dispositivo.
6. Clicar em **Atualizar pendrive**.
7. O aplicativo verifica espaço e compatibilidade, grava em uma área temporária e valida os arquivos por SHA-256.
8. Somente após a validação, a nova versão passa a ser a versão ativa.
9. Aguardar a mensagem **Pronto para remover** antes de retirar o dispositivo.
10. Conectar o pendrive à televisão e iniciar ou confirmar a reprodução, conforme o perfil daquele modelo.

O aplicativo apresentará estados claros: aguardando pendrive, reconhecido, atualização disponível, atualizando, verificando, pronto para remover e erro.

## Reconhecimento seguro do pendrive

O Windows permite que um aplicativo em execução detecte a conexão de dispositivos removíveis. Isso não será tratado como boot e não dependerá de `autorun.inf`.

Um pendrive será reconhecido como pertencente ao Master Health Play somente quando possuir um marcador técnico criado durante sua preparação, com identificador próprio e versão do formato. O rótulo da unidade poderá ajudar a pessoa a identificá-lo, mas não será a única validação. O sistema nunca atualizará automaticamente o primeiro dispositivo removível encontrado e não apagará arquivos de um pendrive desconhecido.

A preparação inicial e qualquer formatação exigirão confirmação explícita. Para reduzir falhas, recomenda-se um pendrive dedicado ao produto.

Se nenhum pendrive preparado for encontrado, o aplicativo oferecerá **Preparar novo pendrive**. A pessoa poderá comprar outro dispositivo ou reutilizar um pendrive compatível, conferir a unidade selecionada, escolher se deseja manter ou apagar o conteúdo existente e confirmar a preparação. Ao final, o aplicativo criará o marcador técnico, a estrutura de pastas e instalará o pacote atual.

A preparação sem formatação será preferida quando o sistema de arquivos já for compatível. Se for necessário formatar, o aplicativo avisará de forma destacada que todos os arquivos serão apagados, exigirá uma segunda confirmação e nunca selecionará a unidade do Windows.

## Integridade da atualização

- verificar espaço livre e sistema de arquivos antes de começar;
- copiar o pacote para uma área temporária no pendrive;
- validar tamanho e SHA-256 de cada arquivo;
- preservar a versão anterior até a nova estar completa;
- ativar o novo manifesto somente depois da validação;
- fechar todas as gravações antes de informar que o pendrive pode ser removido;
- oferecer diagnóstico legível sem registrar dados de pacientes.

Esse processo reduz bastante o risco de pacote incompleto ou corrompido, mas nenhum programa consegue garantir integridade se o pendrive for removido fisicamente durante a gravação.

## Comportamento na televisão

A televisão não executará o aplicativo Windows nem o sistema Master Pulse. Pelo USB, ela enxergará arquivos de mídia prontos, como MP4 e JPG.

O reconhecimento e o início automático não são universais: algumas TVs abrem o conteúdo USB, outras apenas mostram um aviso, e outras exigem escolher **USB**, selecionar o vídeo e ativar repetição pelo controle remoto. Modelos profissionais de sinalização costumam oferecer mais opções. Marca, modelo e configuração precisam ser testados antes de prometer reprodução automática.

No futuro Player por HDMI, a televisão funcionará como monitor: o equipamento externo iniciará o sistema e enviará imagem e som. A troca automática para a entrada HDMI poderá depender de HDMI-CEC e da configuração da TV; sem isso, a entrada será selecionada manualmente.

## Compatibilidade do pendrive

O sistema de arquivos será definido depois do inventário das TVs:

- **FAT32:** maior compatibilidade com aparelhos antigos, mas limita cada arquivo a 4 GB;
- **exFAT:** aceita arquivos maiores, mas pode não ser reconhecido por televisões antigas.

Codec, resolução, tamanho máximo de arquivo e modo de repetição também serão validados em cada modelo real.

## Limitações

- atualização iniciada por uma pessoa no computador e instalação física na TV;
- sem Google Sheets direto na TV;
- sem SignalR ou diagnóstico remoto;
- início automático e comportamento de repetição dependentes do modelo da televisão;
- risco de falha se o dispositivo for retirado durante uma gravação;
- sequência e duração dos JPEGs dependentes do recurso de apresentação da TV;
- MP4 pendente de validação do codec nos aparelhos reais.

## Privacidade

O pacote não conterá planilha, banco, nome ou CPF. Somente comentários classificados como `Published` poderão aparecer. O manifesto terá apenas metadados técnicos.

## Etapas

1. Concluir os indicadores.
2. Criar o padrão visual Full HD.
3. Montar telas e sequência.
4. Gerar vídeo e imagem de contingência.
5. Implementar o Atualizador USB e a preparação segura do pendrive.
6. Testar em computador e TVs reais.
7. Documentar o perfil de cada TV e a operação do pendrive.

## Conclusão esperada

O pacote deverá iniciar corretamente, repetir sem interrupções, permanecer legível à distância e não expor dados pessoais.

## Estado atual

Padrão Full HD e Gerador Offline implementados, com oito testes automatizados e pacote demonstrativo validado. A etapa aguarda aprovação visual das três prévias em `examples/preview/` antes de avançar para o Atualizador USB.
