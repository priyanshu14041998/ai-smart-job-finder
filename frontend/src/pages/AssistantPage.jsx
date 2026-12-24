import { useCallback, useEffect, useRef, useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import Alert from '../components/Alert.jsx'
import PageHeader from '../components/PageHeader.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { useSubmit } from '../hooks/useSubmit.js'
import { getConversation, getConversations, sendMessage } from '../services/aiService.js'
import { getJob } from '../services/jobService.js'
import { formatDate } from '../utils/format.js'

const JOB_PROMPTS = ['Give me likely interview questions for this job', 'Which topics should I study first?', 'How do I explain the skills I am missing?']
const GENERAL_PROMPTS = ['What should I improve in my resume first?', 'Which roles fit my experience?', 'Help me introduce myself in an interview']

export default function AssistantPage() {
  const [params, setParams] = useSearchParams()
  const jobId = Number(params.get('jobId')) || null
  const [conversation, setConversation] = useState(null)
  const [text, setText] = useState('')
  const [pendingText, setPendingText] = useState(null)
  const endRef = useRef(null)
  const history = useLoad(getConversations)
  const job = useLoad(useCallback((signal) => (jobId ? getJob(jobId, signal) : Promise.resolve(null)), [jobId])).data?.job

  const send = useSubmit(async (message) => {
    setPendingText(message)
    try {
      setConversation(await sendMessage({ conversationId: conversation?.conversationId ?? null, jobId, message }))
      setText('')
    } finally {
      setPendingText(null)
    }
  })
  const open = useSubmit(async (id) => {
    setConversation(await getConversation(id))
    setParams({})
  })

  useEffect(() => {
    endRef.current?.scrollIntoView({ block: 'nearest' })
  }, [conversation, pendingText])

  const messages = [...(conversation?.messages ?? []), ...(pendingText ? [{ role: 'User', content: pendingText }] : [])]
  const prompts = jobId ? JOB_PROMPTS : GENERAL_PROMPTS

  return (
    <>
      <PageHeader
        title="Career assistant"
        description={job ? `Preparing for ${job.title} at ${job.companyName}` : 'Ask about your resume, your job search or an interview'}
      />
      <div className="grid items-start gap-6 lg:grid-cols-[1fr_16rem]">
        <section className="card flex h-[36rem] max-h-[75dvh] flex-col">
          <div className="flex-1 space-y-4 overflow-y-auto p-5" aria-live="polite">
            {messages.length === 0 && (
              <div>
                <p className="text-sm text-muted">The assistant knows your latest resume{jobId ? ' and this job' : ''}. Try:</p>
                <div className="mt-3 flex flex-wrap gap-2">
                  {prompts.map((prompt) => (
                    <button key={prompt} type="button" className="btn btn-secondary text-left" disabled={send.isPending} onClick={() => send.submit(prompt)}>
                      {prompt}
                    </button>
                  ))}
                </div>
              </div>
            )}
            {messages.map((message, index) => (
              <div key={index} className={`flex ${message.role === 'User' ? 'justify-end' : ''}`}>
                <p
                  className={`max-w-[85%] rounded-xl px-4 py-3 text-sm leading-relaxed [overflow-wrap:anywhere] whitespace-pre-wrap ${
                    message.role === 'User' ? 'bg-brand text-white' : 'bg-canvas'
                  }`}
                >
                  {message.content}
                </p>
              </div>
            ))}
            {send.isPending && <p className="text-sm text-muted">Thinking…</p>}
            <div ref={endRef} />
          </div>
          <form
            className="border-t border-line p-4"
            onSubmit={(event) => {
              event.preventDefault()
              if (text.trim()) send.submit(text.trim())
            }}
          >
            {(send.error ?? open.error) && (
              <div className="mb-3">
                <Alert>{send.error ?? open.error}</Alert>
              </div>
            )}
            <div className="flex gap-2">
              <input className="input" aria-label="Your message" placeholder="Type your question" maxLength={2000} value={text} onChange={(e) => setText(e.target.value)} />
              <button type="submit" className="btn btn-primary" disabled={send.isPending || !text.trim()}>
                Send
              </button>
            </div>
            <p className="mt-2 text-xs text-muted">Your resume and messages are sent to Google Gemini. AI answers can be wrong.</p>
          </form>
        </section>
        <aside className="card p-5">
          <button
            type="button"
            className="btn btn-secondary w-full"
            onClick={() => {
              setConversation(null)
              history.reload()
            }}
          >
            New conversation
          </button>
          <h2 className="mt-5 text-sm font-bold">Earlier</h2>
          <ul className="mt-2 space-y-2">
            {history.data?.map((item) => (
              <li key={item.conversationId}>
                <button type="button" className="w-full cursor-pointer truncate text-left text-sm text-brand hover:underline" onClick={() => open.submit(item.conversationId)}>
                  {item.firstMessage}
                </button>
                <span className="text-xs text-muted">{formatDate(item.startedAtUtc)}</span>
              </li>
            ))}
            {history.data?.length === 0 && <li className="text-sm text-muted">Nothing yet.</li>}
          </ul>
        </aside>
      </div>
    </>
  )
}
