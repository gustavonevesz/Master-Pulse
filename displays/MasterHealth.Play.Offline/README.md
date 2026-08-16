# Master Health Play Offline

Entrega de contingência do Master Health Play para televisões que reproduzem conteúdo diretamente por pendrive. O produto principal passou a ser o [Player conectado](../MasterHealth.Play.Player/README.md), executado em equipamento HDMI.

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

O padrão inicial usa fundo azul-petróleo muito escuro, superfícies em petróleo, textos brancos, textos secundários azul-acinzentados e realce turquesa. Na prévia, qualquer área excedente fora do quadro 16:9 recebe a mesma cor do painel, evitando cantos pretos sem esticar ou cortar o conteúdo. As telas preservam margens amplas, alto contraste e números grandes. A comunicação pública utiliza somente **Master Health**; “Master Pulse” permanece restrito ao código e à equipe técnica.

Os depoimentos aparecem em até quatro cartões verticais, altos e estreitos, alinhados lado a lado em uma única fileira. Quantidades menores são centralizadas.

Cada cartão prioriza a leitura à distância, utiliza margens internas superiores e inferiores ampliadas e é dividido em três áreas: notas, depoimento e identificação. O comentário usa tipografia maior e adaptativa, com quebra calculada e centralização vertical no espaço principal. As notas aparecem em dois blocos minimalistas com cantos arredondados. Uma linha discreta separa o rodapé, que apresenta paciente e profissional com rótulos maiores em peso normal e nomes ampliados; quando o nome da paciente estiver ausente, usa **Paciente Master Health**.

O carrossel mantém quatro cartões visíveis e avança um depoimento por vez: o primeiro sai pela esquerda, os três seguintes avançam e um novo cartão entra pela direita. A prévia usa transição de 1,1 segundo e inicia um avanço a cada 6,5 segundos; assim, cada cartão permanece visível por aproximadamente 26 segundos. Os 12 depoimentos mais recentes percorrem o ciclo sem repetição antes do reinício.

## Conteúdo previsto

- total de avaliações;
- médias de enfermagem e atendimento médico;
- percentual de notas altas;
- comentários positivos aprovados automaticamente;
- notas de enfermagem e atendimento médico em cada depoimento;
- nome do profissional responsável;
- nome consentido da paciente nos depoimentos publicados;
- identidade visual e data da geração.

## Saída atual

```text
output/
├── slide-01-overview.jpg
├── slide-03-comments-01.jpg
├── slide-03-comments-02.jpg
├── ... uma tela para cada grupo de quatro depoimentos
├── fallback.jpg
└── manifest.json
```

Todas as imagens são geradas em 1920 × 1080. O manifesto registra versão, dimensões, tamanho, finalidade, duração e SHA-256 de cada arquivo. O padrão dos JPEGs de contingência permanece em 10 segundos para indicadores e 30 segundos para cada grupo de quatro depoimentos. O movimento contínuo validado no navegador será produzido em MP4 somente depois dos testes reais definirem codec e perfil compatíveis.

## Executar o gerado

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

## Onde entra o pendrive

O Gerador Offline cria o pacote em uma pasta do computador. A página em `localhost` serve apenas para revisar a aparência e não é o programa final da televisão.

O pendrive entra na etapa seguinte, com o **Atualizador USB**. Esse aplicativo detectará ou preparará o dispositivo, receberá o pacote do gerador, copiará somente os arquivos do manifesto e verificará todos os hashes. Até essa etapa ficar pronta, qualquer cópia manual será apenas um teste técnico, não o fluxo operacional definitivo.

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

O pacote não conterá planilha, banco, CPF ou outro número de documento. Somente comentários classificados como `Published` poderão aparecer. Cada cartão poderá mostrar o nome consentido da paciente, o profissional responsável e as duas notas; quando o nome estiver ausente, usará **Paciente Master Health**. O manifesto terá apenas metadados técnicos.

## Etapas

1. Concluir os indicadores.
2. Criar o padrão visual Full HD.
3. Montar telas e sequência.
4. Gerar vídeo e imagem de contingência.
5. Implementar o Atualizador USB e a preparação segura do pendrive.
6. Testar em computador e TVs reais.
7. Documentar o perfil de cada TV e a operação do pendrive.

## Conclusão esperada

O pacote deverá iniciar corretamente, repetir sem interrupções, permanecer legível à distância e não expor documentos ou dados pessoais não autorizados.

## Estado atual

Padrão Full HD e Gerador Offline concluídos. A sequência exibe indicadores gerais e depois o carrossel; a tela de evolução foi removida. A prévia mantém quatro cartões verticais e move um cartão por vez, com paciente, profissional, notas destacadas e comentários ampliados. Os JPEGs permanecem como contingência estática. O Atualizador USB e o MP4 foram repriorizados para depois da primeira implantação do Player conectado, sem remover o código ou as decisões já concluídas.
