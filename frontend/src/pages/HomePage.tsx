import { ArrowRight, BookOpen, BrainCircuit, Network } from 'lucide-react'

const areas = [
  {
    title: 'Yazılım geliştirme',
    description: 'Programlama dilleri, yazılım tasarımı ve mühendislik pratikleri.',
    icon: BrainCircuit,
  },
  {
    title: 'Veri yapıları ve algoritmalar',
    description: 'Temel algoritmaları ve karmaşıklık analizini keşfedin.',
    icon: Network,
  },
  {
    title: 'Bilgisayar ağları',
    description: 'Ağ protokolleri ve dağıtık sistemler hakkında öğrenin.',
    icon: BookOpen,
  },
]

function HomePage() {
  return (
    <main className="min-h-screen px-6 py-10 sm:px-10">
      <div className="mx-auto max-w-5xl">
        <header className="flex items-center gap-3">
          <div className="grid size-10 place-items-center rounded-xl bg-brand text-white">
            <BrainCircuit aria-hidden="true" size={22} />
          </div>
          <span className="text-xl font-semibold tracking-tight text-navy">EngiMind</span>
        </header>

        <section className="py-24 text-center sm:py-32">
          <p className="mb-4 text-sm font-semibold uppercase tracking-[0.18em] text-brand">
            Mühendislik bilgisi, daha erişilebilir
          </p>
          <h1 className="mx-auto max-w-3xl text-4xl font-semibold tracking-tight text-navy sm:text-6xl">
            Bugün ne öğrenmek istersin?
          </h1>
          <p className="mx-auto mt-6 max-w-2xl text-lg leading-8 text-slate-600">
            Bilgisayar mühendisliği konularını keşfetmek için EngiMind altyapısı hazır.
            Doküman destekli yapay zekâ sohbeti sonraki geliştirme aşamalarında eklenecek.
          </p>
          <button
            className="mt-9 inline-flex items-center gap-2 rounded-lg bg-brand px-5 py-3 font-medium text-white transition hover:bg-blue-700"
            disabled
            title="Sohbet özellikleri sonraki aşamada eklenecek"
            type="button"
          >
            Sohbet yakında
            <ArrowRight aria-hidden="true" size={18} />
          </button>
        </section>

        <section aria-label="Mühendislik konuları" className="grid gap-4 md:grid-cols-3">
          {areas.map(({ title, description, icon: Icon }) => (
            <article
              className="rounded-2xl border border-slate-200 bg-white p-6 shadow-sm"
              key={title}
            >
              <Icon aria-hidden="true" className="text-brand" size={24} />
              <h2 className="mt-4 font-semibold text-navy">{title}</h2>
              <p className="mt-2 text-sm leading-6 text-slate-600">{description}</p>
            </article>
          ))}
        </section>
      </div>
    </main>
  )
}

export default HomePage
