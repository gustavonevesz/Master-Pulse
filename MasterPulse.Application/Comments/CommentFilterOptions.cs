namespace MasterPulse.Application.Comments;

public sealed class CommentFilterOptions
{
    public int MinimumNursingScore { get; init; } = 8;
    public int MinimumMedicalScore { get; init; } = 8;
    public int MinimumCommentLength { get; init; } = 10;
    public int MaximumCommentLength { get; init; } = 280;

    public IReadOnlyCollection<string> PositiveExpressions { get; init; } = DefaultPositiveExpressions;
    public IReadOnlyCollection<string> NegativeExpressions { get; init; } = DefaultNegativeExpressions;
    public IReadOnlyCollection<string> OffensiveExpressions { get; init; } = [];

    public static readonly string[] DefaultPositiveExpressions =
    [
        "excelente", "otimo", "otima", "muito bom", "muito boa", "maravilhoso", "maravilhosa",
        "perfeito", "perfeita", "bem atendido", "bem atendida", "bem recebido", "bem recebida",
        "atencioso", "atenciosa", "atenciosos", "atenciosas", "educado", "educada", "prestativo",
        "prestativa", "prestativos", "prestativas", "cuidadoso", "cuidadosa", "cuidadosos", "cuidadosas",
        "profissional", "profissionais", "competente", "competentes", "gentil", "gentis", "cordial",
        "cordiais", "acolhedor", "acolhedora", "acolhedores", "acolhedoras", "humanizado", "humanizada",
        "parabens", "agradeco", "agradecida", "agradecido", "muito obrigada", "muito obrigado", "recomendo",
        "super recomendo", "satisfeita", "satisfeito", "amei", "adorei", "apaixonada", "apaixonado",
        "explicou muito bem", "tirou minhas duvidas", "esclareceu minhas duvidas", "atendimento rapido",
        "atendimento humanizado", "equipe maravilhosa", "equipe excelente", "equipe atenciosa", "resultado lindo",
        "resultado maravilhoso", "cirurgia ficou linda", "fiquei feliz", "estou muito feliz"
    ];

    public static readonly string[] DefaultNegativeExpressions =
    [
        "nao gostei", "ficou a desejar", "deixou a desejar", "horrivel", "ruim", "precisa melhorar",
        "precisa de melhoria", "poderia melhorar", "tem que melhorar", "desaprovado", "desaprovada",
        "mal atendida", "mal atendido", "nao fui atendida bem", "nao fui atendido bem", "desatencao",
        "sem cuidado", "falta de cuidado", "sem atencao", "falta de atencao", "demorou", "demora",
        "demorado", "demorada", "esperei muito", "tempo de espera", "decepcionada", "decepcionado",
        "decepcionante", "insatisfeita", "insatisfeito", "insatisfatorio", "nao recomendo", "nao voltaria",
        "nao resolveu", "nao explicou", "nao esclareceu", "faltou explicacao", "faltou esclarecimento",
        "sem esclarecimento", "sem orientacao", "nao deu atencao", "tratou mal", "grosseiro", "grosseira",
        "grosseria", "desorganizado", "desorganizada", "desorganizacao", "pessimo", "pessima", "terrivel",
        "lamentavel", "descaso", "negligencia", "abandono", "problema", "erro", "falha", "reclamacao",
        "reclamar", "desconfortavel", "constrangida", "constrangido", "sem suporte", "falta de suporte"
    ];
}
