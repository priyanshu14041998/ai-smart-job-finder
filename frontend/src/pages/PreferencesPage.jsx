import { useState } from 'react'
import Alert from '../components/Alert.jsx'
import FormField from '../components/FormField.jsx'
import PageHeader from '../components/PageHeader.jsx'
import Spinner from '../components/Spinner.jsx'
import { useLoad } from '../hooks/useLoad.js'
import { useSubmit } from '../hooks/useSubmit.js'
import { getPreferences, updatePreferences } from '../services/jobService.js'

const toList = (text) => text.split(',').map((item) => item.trim()).filter(Boolean)

export default function PreferencesPage() {
  const { data, error, setData } = useLoad(getPreferences)
  const [isSaved, setIsSaved] = useState(false)
  const save = useSubmit(async (event) => {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    setData(
      await updatePreferences({
        experienceYears: form.get('experience') === '' ? null : Number(form.get('experience')),
        preferredRoles: toList(form.get('roles')),
        preferredLocations: toList(form.get('locations')),
      }),
    )
    setIsSaved(true)
  })

  return (
    <>
      <PageHeader title="Preferences" description="Used to calculate your job matches" />
      <Alert>{error}</Alert>
      {!data && !error && <Spinner />}
      {data && (
        <form onSubmit={save.submit} onChange={() => setIsSaved(false)} className="card max-w-xl space-y-5 p-6">
          <Alert>{save.error}</Alert>
          <FormField
            label="Years of professional experience"
            name="experience"
            type="number"
            min={0}
            max={60}
            step={0.5}
            defaultValue={data.experienceYears ?? ''}
            hint="Enter 0 if you are a fresher. If empty, the AI analysis of your resume is used."
          />
          <FormField label="Preferred locations" name="locations" defaultValue={data.preferredLocations.join(', ')} placeholder="Pune, Bengaluru" hint="Separate with commas." />
          <FormField
            label="Preferred job titles"
            name="roles"
            defaultValue={data.preferredRoles.join(', ')}
            placeholder=".NET Developer, Full Stack Developer"
            hint="The first one is used for searches on Naukri, Indeed, LinkedIn and other job sites."
          />
          <button type="submit" className="btn btn-primary" disabled={save.isPending || isSaved}>
            {isSaved ? 'Saved' : 'Save preferences'}
          </button>
        </form>
      )}
    </>
  )
}
