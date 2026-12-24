import { formatDateTime } from '../utils/format.js'
import ScoreMeter from './ScoreMeter.jsx'
import Tags from './Tags.jsx'

const SKILL_GROUPS = {
  Language: 'Languages',
  Frontend: 'Frontend',
  Backend: 'Backend',
  Framework: 'Frameworks and libraries',
  Database: 'Databases',
  Cloud: 'Cloud',
  Tool: 'Tools',
  Soft: 'Soft skills',
  Other: 'Other',
}

function Section({ title, children }) {
  return (
    <section className="card p-6">
      <h2 className="font-bold">{title}</h2>
      <div className="mt-3 text-sm leading-relaxed">{children}</div>
    </section>
  )
}

function BulletList({ items }) {
  return (
    <ul className="list-disc space-y-1.5 pl-5 marker:text-brand">
      {items.map((item, index) => (
        <li key={index}>{item}</li>
      ))}
    </ul>
  )
}

function Entries({ items, title, details }) {
  return (
    <ul className="space-y-3">
      {items.map((item, index) => (
        <li key={index}>
          <p className="font-semibold">{title(item)}</p>
          <p className="text-muted">{details(item).filter(Boolean).join(' · ')}</p>
        </li>
      ))}
    </ul>
  )
}

function Facts({ facts }) {
  const contact = [facts.fullName, facts.email, facts.phone, facts.location].filter(Boolean)
  const skillGroups = Object.entries(SKILL_GROUPS)
    .map(([category, label]) => [label, facts.skills.filter((s) => s.category === category).map((s) => s.name)])
    .filter(([, names]) => names.length > 0)

  return (
    <Section title="Found in your resume">
      <p className="text-muted">Only what your resume states. If something is missing, make it clearer in your CV.</p>
      <div className="mt-5 grid gap-6 lg:grid-cols-2">
        <div className="space-y-5">
          {contact.length > 0 && (
            <div>
              <h3 className="mb-2 font-bold">Contact</h3>
              {contact.map((line) => (
                <p key={line} className="break-words">
                  {line}
                </p>
              ))}
            </div>
          )}
          {skillGroups.map(([label, names]) => (
            <div key={label}>
              <h3 className="mb-2 font-bold">{label}</h3>
              <Tags items={names} />
            </div>
          ))}
        </div>
        <div className="space-y-5">
          {facts.experience.length > 0 && (
            <div>
              <h3 className="mb-2 font-bold">Experience</h3>
              <Entries items={facts.experience} title={(e) => e.title ?? e.company} details={(e) => [e.title && e.company, e.period]} />
            </div>
          )}
          {facts.projects.length > 0 && (
            <div>
              <h3 className="mb-2 font-bold">Projects</h3>
              <Entries items={facts.projects} title={(p) => p.name} details={(p) => [p.description]} />
            </div>
          )}
          {facts.education.length > 0 && (
            <div>
              <h3 className="mb-2 font-bold">Education</h3>
              <Entries items={facts.education} title={(e) => e.qualification} details={(e) => [e.institution, e.year]} />
            </div>
          )}
          {facts.certifications.length > 0 && (
            <div>
              <h3 className="mb-2 font-bold">Certifications</h3>
              <BulletList items={facts.certifications} />
            </div>
          )}
          {facts.achievements.length > 0 && (
            <div>
              <h3 className="mb-2 font-bold">Achievements</h3>
              <BulletList items={facts.achievements} />
            </div>
          )}
        </div>
      </div>
    </Section>
  )
}

export default function ResumeAnalysis({ analysis }) {
  const years = analysis.totalExperienceYears
  return (
    <div className="space-y-4">
      <div className="grid gap-4 sm:grid-cols-3">
        <ScoreMeter label="Resume score" value={analysis.overallScore} hint="Content, results and clarity for your level" />
        <ScoreMeter label="ATS score" value={analysis.atsScore} hint="How well screening software can read it" />
        <div className="card p-5">
          <p className="text-sm text-muted">Professional experience</p>
          <p className="mt-1 text-3xl font-bold tracking-tight">
            {years ?? '–'}
            {years !== null && (
              <span className="text-base font-semibold text-muted"> {years === 1 ? 'year' : 'years'}</span>
            )}
          </p>
          <p className="mt-3 text-xs text-muted">
            {years === null ? 'Add employment dates so this can be calculated' : 'Calculated from your employment dates'}
          </p>
        </div>
      </div>

      <Section title="Your profile">
        <p>{analysis.summary}</p>
      </Section>

      <div className="grid gap-4 md:grid-cols-2">
        <Section title="Strengths">
          <BulletList items={analysis.strengths} />
        </Section>
        <Section title="What to improve">
          <BulletList items={analysis.weaknesses} />
        </Section>
        <Section title="Technical skills">
          <p>{analysis.technicalSkillAnalysis}</p>
        </Section>
        <Section title="Experience">
          <p>{analysis.experienceAnalysis}</p>
        </Section>
        <Section title="ATS suggestions">
          <BulletList items={analysis.atsSuggestions} />
        </Section>
        <Section title="Skills worth learning">
          <Tags items={analysis.recommendedSkills} />
          <p className="mt-3 text-muted">Add these to your resume only once you really have them.</p>
        </Section>
        <Section title="Roles that fit you">
          <Tags items={analysis.recommendedRoles} />
        </Section>
        <Section title="Companies to look at">
          <Tags items={analysis.recommendedCompanies} />
          <p className="mt-3 text-muted">AI suggestions for your profile, not confirmed job openings.</p>
        </Section>
      </div>

      {analysis.facts && <Facts facts={analysis.facts} />}

      <p className="text-xs text-muted">
        Analyzed {formatDateTime(analysis.analyzedAtUtc)} with {analysis.aiModel}. Scores are AI estimates and can vary
        between runs.
      </p>
    </div>
  )
}
