# 0008 — Nome consentido da paciente nos depoimentos

## Estado

Aceita em 2 de agosto de 2026. Substitui a decisão 0007.

## Contexto

A equipe de TI confirmou que a exibição do nome da paciente foi discutida e autorizada pelos proprietários da empresa e que existe consentimento da própria paciente. A empresa considera importante identificar a autoria do depoimento, mas determinou que números de documentos não sejam exibidos.

## Decisão

- depoimentos classificados como `Published` podem guardar e exibir o nome consentido da paciente;
- o nome é normalizado, limitado a 200 caracteres e persistido como `PatientDisplayName`;
- comentários bloqueados não guardam o nome de exibição da paciente;
- quando o nome estiver ausente, o cartão usa **Paciente Master Health**;
- CPF e outros números de documentos continuam transitórios, sem coluna no banco, sem envio ao renderer e sem inclusão no pacote da televisão;
- a empresa é responsável por manter o consentimento aplicável na origem da pesquisa.

## Consequências

- cada cartão pode mostrar paciente e profissional responsável;
- o pacote da televisão passa a conter o nome das pacientes cujos depoimentos foram publicados;
- a planilha e os pacotes reais exigem os mesmos controles de acesso adotados para dados pessoais;
- retirar ou alterar um consentimento exigirá atualizar a fonte e gerar novamente o pacote de exibição.
