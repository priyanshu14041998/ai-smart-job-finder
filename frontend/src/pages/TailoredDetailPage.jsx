import { useCallback, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import PageHeader from '../components/PageHeader.jsx'
import Spinner from '../components/Spinner.jsx'
import Tags from '../components/Tags.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { useSubmit } from '../hooks/useSubmit.js'
import { answerQuestions, confirmTailoredResume, deleteTailoredResume, downloadTailoredPdf, getTailoredResume } from '../services/aiService.js'

function EntryList({ title, entries }) {
  if (entries.length === 0) return null
  return (
    <section className="mt-5">
      <h3 className="border-b border-line pb-1 font-bold text-brand-dark">{title}</h3>
      {entries.map((entry, index) => (
        <div key={index} className="mt-3">
          <p>
            <span className="font-semibold">{entry.title}</span>
            {entry.subtitle && `, ${entry.subtitle}`}
            {entry.period && <span className="text-muted"> · {entry.period}</span>}
          </p>
          <ul className="mt-1 list-disc pl-5">
            {entry.bullets.map((bullet, i) => (
              <li key={i}>{bullet}</li>
            ))}
          </ul>
        </div>
      ))}
    </section>
  )
}

function ResumePreview({ content }) {
  return (
    <div className="text-sm leading-relaxed [overflow-wrap:anywhere]">
      <p className="text-xl font-bold">{content.fullName}</p>
      {content.headline && <p className="text-brand-dark">{content.headline}</p>}
      <p className="text-muted">{content.contact.join(' | ')}</p>
      {content.summary && (
        <section className="mt-5">
          <h3 className="border-b border-line pb-1 font-bold text-brand-dark">Summary</h3>
          <p className="mt-2">{content.summary}</p>
        </section>
      )}
      {content.skills.length > 0 && (
        <section className="mt-5">
          <h3 className="border-b border-line pb-1 font-bold text-brand-dark">Skills</h3>
          <p className="mt-2">{content.skills.join(', ')}</p>
        </section>
      )}
      <EntryList title="Experience" entries={content.experience} />
      <EntryList title="Projects" entries={content.projects} />
      <EntryList title="Education" entries={content.education} />
      {content.certifications.length > 0 && (
        <section className="mt-5">
          <h3 className="border-b border-line pb-1 font-bold text-brand-dark">Certifications</h3>
          <ul className="mt-2 list-disc pl-5">
            {content.certifications.map((c) => (
              <li key={c}>{c}</li>
            ))}
          </ul>
        </section>
      )}
    </div>
  )
}

function Questions({ questions, onSubmit, isPending }) {
  return (
    <section className="card p-6">
      <h2 className="font-bold">Can you add something?</h2>
      <p className="mt-1 text-sm text-muted">
        The job asks for things your resume does not mention. Answer only what is true and skip the rest.
      </p>
      <form
        className="mt-4 space-y-4"
        onSubmit={(event) => {
          event.preventDefault()
          const form = new FormData(event.currentTarget)
          onSubmit(questions.map((question, i) => ({ question, answer: form.get(`q${i}`) })).filter((a) => a.answer.trim()))
        }}
      >
        {questions.map((question, i) => (
          <label key={question} className="block text-sm font-semibold">
            {question}
            <textarea name={`q${i}`} className="input mt-1.5 font-normal" rows={2} maxLength={1000} />
          </label>
        ))}
        <button type="submit" className="btn btn-primary" disabled={isPending}>
          {isPending ? 'Updating, up to a minute…' : 'Update resume with my answers'}
        </button>
      </form>
    </section>
  )
}

export default function TailoredDetailPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const { data, error, setData } = useLoad(useCallback((signal) => getTailoredResume(id, signal), [id]))
  const [isChecked, setIsChecked] = useState(false)

  const answer = useSubmit(async (answers) => {
    setData(await answerQuestions(id, answers))
    setIsChecked(false)
  })
  const confirm = useSubmit(async () => setData(await confirmTailoredResume(id)))
  const download = useSubmit(() => downloadTailoredPdf(id, `${data.document.content.fullName} - ${data.companyName}.pdf`))
  const remove = useSubmit(async () => {
    if (!window.confirm('Delete this tailored resume?')) return
    await deleteTailoredResume(id)
    navigate('/tailored', { replace: true })
  })
  const isFinal = data?.status === 'Final'
  const doc = data?.document

  return (
    <>
      <Link to="/tailored" className="mb-4 inline-block text-sm font-semibold text-brand hover:underline">
        ← Tailored resumes
      </Link>
      <Alert>{error}</Alert>
      {!data && !error && <Spinner />}
      {data && (
        <>
          <div className="flex flex-wrap items-start justify-between gap-x-4">
            <PageHeader title={data.jobTitle} description={data.companyName} />
            <button type="button" className="btn btn-secondary mb-6" disabled={remove.isPending} onClick={remove.submit}>
              Delete
            </button>
          </div>
          <div className="space-y-4">
            <Alert>{answer.error ?? confirm.error ?? download.error ?? remove.error}</Alert>
            <div className="grid gap-4 md:grid-cols-2">
              <section className="card p-6">
                <h2 className="mb-3 font-bold">Skills you match</h2>
                {data.matchingSkills.length > 0 ? <Tags items={data.matchingSkills} /> : <p className="text-sm text-muted">None found.</p>}
                <h2 className="mt-5 mb-3 font-bold">Asked for, but not in your resume</h2>
                {data.missingSkills.length > 0 ? <Tags items={data.missingSkills} tone="plain" /> : <p className="text-sm text-muted">Nothing.</p>}
              </section>
              <section className="card p-6">
                <h2 className="font-bold">What changed</h2>
                <ul className="mt-3 list-disc space-y-1.5 pl-5 text-sm marker:text-brand">
                  {doc.changes.map((change, i) => (
                    <li key={i}>{change}</li>
                  ))}
                </ul>
              </section>
            </div>
            {doc.removed.length > 0 && (
              <section className="card border-amber-300 bg-amber-50 p-6 text-sm">
                <h2 className="font-bold">Removed because your resume does not support it</h2>
                <ul className="mt-3 list-disc space-y-1.5 pl-5">
                  {doc.removed.map((item, i) => (
                    <li key={i}>{item}</li>
                  ))}
                </ul>
              </section>
            )}
            {doc.questions.length > 0 && <Questions questions={doc.questions} onSubmit={answer.submit} isPending={answer.isPending} />}
            <div className="grid items-start gap-4 lg:grid-cols-2">
              <section className="card p-6">
                <h2 className="mb-4 text-sm font-bold text-muted">Your original</h2>
                <pre className="font-sans text-sm leading-relaxed [overflow-wrap:anywhere] whitespace-pre-wrap">{data.originalText}</pre>
              </section>
              <section className="card border-brand p-6">
                <h2 className="mb-4 text-sm font-bold text-muted">Tailored version</h2>
                <ResumePreview content={doc.content} />
              </section>
            </div>
            <section className="card p-6">
              {isFinal ? (
                <div className="flex flex-wrap items-center justify-between gap-4">
                  <p className="text-sm font-semibold">Confirmed by you and ready to send.</p>
                  <button type="button" className="btn btn-primary" disabled={download.isPending} onClick={download.submit}>
                    Download PDF
                  </button>
                </div>
              ) : (
                <>
                  <label className="flex items-start gap-3 text-sm">
                    <input type="checkbox" className="mt-1 size-4 accent-brand" checked={isChecked} onChange={(e) => setIsChecked(e.target.checked)} />
                    I have read the tailored version, and everything in it is true.
                  </label>
                  <button type="button" className="btn btn-primary mt-4" disabled={!isChecked || confirm.isPending || answer.isPending} onClick={confirm.submit}>
                    Confirm and unlock PDF
                  </button>
                </>
              )}
            </section>
          </div>
        </>
      )}
    </>
  )
}
