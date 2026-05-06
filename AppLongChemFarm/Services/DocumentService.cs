using AppLongChemFarm.Models;

namespace AppLongChemFarm.Services
{
    public sealed class DocumentService : IDocumentService
    {
        private readonly List<DocumentCategory> _categories = new()
        {
            new DocumentCategory
            {
                Id = "docs-dalfarm",
                Title = "Документы предприятия",
                Icon = "📘",
                Documents = new List<DocumentItem>
                {
                    new() { Title = "Персонал предприятия. Общие требования",                    FileName = "docs-dalfarm/Personal_predpriatia_Obschie_trebovania.pdf" },
                    new() { Title = "Порядок подготовки к работе",                               FileName = "docs-dalfarm/Poryadok_podgotovki_k_rabote.pdf" },
                    new() { Title = "Порядок посещения цехов основного производства",             FileName = "docs-dalfarm/Poryadok_poseschenia_tsekhov_osnovnogo_proizvodstva.pdf" },
                    new() { Title = "Технологическая одежда",                                    FileName = "docs-dalfarm/Tekhnologicheskaya_odezhda.pdf" },
                    new() { Title = "Подготовка и обращение технологической одежды",              FileName = "docs-dalfarm/Podgotovka_i_obraschenie_tekhnologicheskoy_odezhdy.pdf" },
                    new() { Title = "Порядок подготовки персонала в ампульном цехе",              FileName = "docs-dalfarm/Poryadok_podgotovki_personala_v_ampulnom_tsekhe.pdf" },
                    new() { Title = "Порядок подготовки персонала галеново-мазевого цеха к работе", FileName = "docs-dalfarm/Poryadok_podgotovk_personala_galenovo-mazevogo_tsekha_k_rabote.pdf" },
                    new() { Title = "Порядок подготовки персонала таблетного цеха к работе",      FileName = "docs-dalfarm/Poryadok_podgotovki_personala_tabletnogo_tsekha_k_rabote.pdf" },
                }
            },
            new DocumentCategory
            {
                Id = "instructions",
                Title = "Инструкции",
                Icon = "⛑️",
                Documents = new List<DocumentItem>
                {
                    new() { Title = "О мерах пожарной безопасности",                                                          FileName = "instructions/about_fire_safety_measures.pdf" },
                    new() { Title = "Инструкция по электробезопасности для неэлектротехнического персонала 1 группы",          FileName = "instructions/Electrical_safety_instructions_for_non-electrical_personnel_assigned_to_Group_1.pdf" },
                    new() { Title = "Об оказании первой помощи пострадавшим на производстве",                                  FileName = "instructions/On_providing_first_aid_to_victims_of_industrial_accidents.pdf" },
                    new() { Title = "По охране труда при работе на ПК",                                                       FileName = "instructions/on_labor_protection_when_working_on_a_personal_computer.pdf" },
                    new() { Title = "Для безопасной остановки производства при аварийных ситуациях",                            FileName = "instructions/for_the_safe_shutdown_of_production_in_the_event_of_emergency_situations.pdf" },
                    new() { Title = "Для ведения делопроизводства в АО «Дальхимфарм»",                                        FileName = "instructions/for_office_work_at_the_open_joint-stock_company_Dalkhimfarm.pdf" },
                    new() { Title = "О действиях при обнаружении посторонних подозрительных предметов на территории предприятия", FileName = "instructions/on_actions_to_be_taken_upon_detection_of_foreign_suspicious_objects_on_the_premises_of_an_enterprise.pdf" },
                }
            }
        };

        public Task<IReadOnlyList<DocumentCategory>> GetCategoriesAsync()
            => Task.FromResult<IReadOnlyList<DocumentCategory>>(_categories);
    }
}
