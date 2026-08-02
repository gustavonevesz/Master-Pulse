# Política de documentação

A documentação faz parte da entrega do Master Pulse e do Master Health Play. Ela deve permanecer suficiente para que o projeto seja clonado e compreendido em outro computador sem depender do histórico de conversas.

## Regra de atualização

Uma mudança deve atualizar a documentação no mesmo commit quando alterar:

- objetivo ou escopo do produto;
- arquitetura ou divisão dos projetos;
- tecnologia, biblioteca ou requisito de execução;
- fonte de dados ou formato da planilha;
- regra de negócio, privacidade ou classificação;
- estrutura do banco de dados;
- forma de geração ou exibição nas televisões;
- processo de instalação, configuração ou operação;
- etapa ou prioridade do roadmap.

## Onde documentar

- `README.md`: visão geral, estado atual, execução e links.
- `docs/ROADMAP.md`: etapas, entregas e progresso.
- `docs/ARCHITECTURE.md`: componentes, responsabilidades e fluxos.
- `docs/decisions/`: decisões relevantes e seus motivos.
- README de cada produto em `displays/`: operação, limites e critérios de conclusão.

## Definição de pronto

Uma etapa só está concluída quando:

1. o código compila;
2. os testes relevantes passam;
3. privacidade e segurança foram revisadas;
4. a documentação afetada foi atualizada;
5. foi criado um commit com escopo claro.
