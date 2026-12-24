import PageHeader from '../components/PageHeader.jsx'
import { useAuth } from '../hooks/useAuth.js'
import { formatDate } from '../utils/format.js'

const STEPS = [
  { title: 'Upload your resume', text: 'Get a score, your strengths and gaps, and ATS suggestions.' },
  { title: 'Discover matching jobs', text: 'See current openings, with the reasons they fit you.' },
  { title: 'Tailor your resume', text: 'Create a version for each job. You confirm every change.' },
]

export default function DashboardPage() {
  const { user } = useAuth()
  return (
    <>
      <PageHeader title={`Welcome, ${user.fullName}`} description={`Member since ${formatDate(user.createdAtUtc)}`} />
      <section className="card p-6" aria-labelledby="steps-title">
        <h2 id="steps-title" className="font-bold">
          How JobFinder will work for you
        </h2>
        <ol className="mt-5 grid gap-6 md:grid-cols-3">
          {STEPS.map((step, index) => (
            <li key={step.title} className="flex gap-3">
              <span className="grid size-8 shrink-0 place-items-center rounded-full bg-brand-soft text-sm font-bold text-brand-dark">
                {index + 1}
              </span>
              <div>
                <h3 className="text-sm font-bold">{step.title}</h3>
                <p className="mt-1 text-sm text-muted">{step.text}</p>
              </div>
            </li>
          ))}
        </ol>
        <p className="mt-6 border-t border-line pt-4 text-sm text-muted">
          Your account is ready. These tools are still being built and will appear here.
        </p>
      </section>
    </>
  )
}
