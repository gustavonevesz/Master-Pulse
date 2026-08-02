# 0003 — Atualização segura do pendrive

## Estado

Aceita em 1 de agosto de 2026.

## Contexto

Copiar manualmente vídeo, imagem e manifesto aumenta a possibilidade de escolher a unidade errada, deixar um pacote incompleto ou remover o pendrive durante a gravação. Também não é seguro depender de execução automática de programas em mídia removível.

O comportamento das televisões diante de um pendrive varia conforme marca, modelo e configuração. Uma televisão normalmente reproduz arquivos compatíveis; ela não executa o aplicativo Windows do Master Health Play.

## Decisão

O Master Health Play Offline terá um Atualizador USB instalado no computador. Enquanto estiver em execução, ele perceberá a inserção de mídia removível pelos eventos do Windows e mostrará a ação **Atualizar pendrive** apenas para um dispositivo preparado e validado.

O dispositivo será identificado por um marcador técnico com identificador e versão do formato, não somente pela letra da unidade ou pelo rótulo. A preparação inicial e qualquer formatação exigirão confirmação explícita.

Quando um dispositivo removível compatível ainda não possuir o marcador, o aplicativo oferecerá **Preparar novo pendrive**. A preparação criará uma nova identidade técnica e a estrutura esperada, permitindo substituir um pendrive perdido ou danificado. Será usada sem formatação quando possível; se a formatação for necessária, haverá aviso de perda de dados, confirmação adicional e bloqueio da unidade do sistema operacional.

A atualização seguirá estas regras:

1. validar identidade, sistema de arquivos e espaço livre;
2. gravar o novo pacote em uma área temporária;
3. verificar tamanho e SHA-256 dos arquivos;
4. preservar a versão anterior enquanto a nova estiver incompleta;
5. ativar o novo manifesto somente após a verificação;
6. informar claramente quando for seguro remover o pendrive.

Não será utilizado `autorun.inf`, execução de aplicativo pela televisão nem atualização silenciosa de qualquer dispositivo removível.

## Consequências

- a operação fica simples e reduz erros de cópia;
- retirar o dispositivo durante a gravação ainda pode causar falha física ou lógica;
- será necessário instalar e iniciar o Atualizador USB no computador;
- o formato FAT32 ou exFAT será escolhido após testar as TVs reais;
- início automático, seleção da entrada e repetição serão documentados por modelo de televisão;
- para HDMI, o equipamento externo executará o Player e a TV funcionará como monitor.
