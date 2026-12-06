import { lazy, Suspense, useState } from 'react'
import { useAuth } from '../../auth/authContext'
import { MOCK_MODE_ENABLED } from '../../config/mockMode'
import Button from '../ui/Button'
import CheckIcon from '../ui/icons/CheckIcon'
import HomeIcon from '../ui/icons/HomeIcon'
import MicrosoftLogo from '../ui/icons/MicrosoftLogo'
import ShieldIcon from '../ui/icons/ShieldIcon'

const MockUserPicker = import.meta.env.DEV && MOCK_MODE_ENABLED ? lazy(() => import('./MockUserPicker')) : null

const MODULES = ['Approve Running Chart', 'Fuel Reconcile', 'Reports & Help']

export interface LoginSignInPanelProps {
  returnTo: string
  titleId: string
}

export default function LoginSignInPanel({ returnTo, titleId }: LoginSignInPanelProps) {
  const { signIn, error, clearError, isConfigured, isRedirecting } = useAuth()
  const [pickerOpen, setPickerOpen] = useState(false)

  const handleSignIn = () => {
    clearError()
    if (MockUserPicker) setPickerOpen(true)
    else signIn({ returnTo })
  }

  return (
    <div className="flex min-w-0 flex-1 flex-col bg-white px-5 pt-6 pb-5 font-inter text-slate-900 md:overflow-y-auto md:px-6 md:pt-8 md:pb-4">
      <p className="inline-flex items-center gap-2 self-start rounded-full border border-slate-200 bg-slate-50 px-3.5 py-1.5 text-[11.5px] font-medium text-slate-500">
        <MicrosoftLogo className="size-3.5" />
        Microsoft Entra ID · Single Sign-On
      </p>

      <h2 id={titleId} className="mt-4 font-jakarta text-[22px] leading-[1.2] font-extrabold tracking-tight text-black">
        Sign in to
        <span className="block text-brand-green">e-Running Chart</span>
      </h2>
      <p className="mt-2 text-[12.5px] leading-snug text-slate-400">
        Use your SLT Mobitel organisation account to access this module securely
      </p>

      <div className="mt-5 flex flex-wrap items-center gap-x-3 gap-y-2 rounded-lg border border-slate-200 bg-[#f1f5fb] px-4 py-3 md:mt-[34px]">
        <HomeIcon className="size-4 shrink-0 text-user-meta" />
        <p className="flex-1 text-[13px] text-slate-800">
          SLT Mobitel · <span className="font-semibold text-user-meta">@intranet.slt.lk</span>
        </p>
        <span className="inline-flex items-center gap-1 rounded-full border border-brand-green/30 bg-brand-green/10 px-2.5 py-1 text-[11px] font-semibold text-[#00733d]">
          <CheckIcon className="size-3" />
          Verified Tenant
        </span>
      </div>

      <Button
        variant="secondary"
        fullWidth
        onClick={handleSignIn}
        disabled={isRedirecting}
        className="relative mt-5 h-[46px] rounded-lg! text-[15px] text-slate-900! ring-slate-400!"
        leftIcon={
          <span className="absolute inset-y-0 left-0 flex w-14 items-center justify-center border-r border-slate-200">
            <MicrosoftLogo className="size-6" />
          </span>
        }
      >
        {isRedirecting ? 'Redirecting to Microsoft…' : 'Sign in with Microsoft'}
      </Button>

      {!isConfigured && !MockUserPicker && (
        <p className="mt-2 text-[12px] text-slate-500">Microsoft sign-in isn't configured for this site yet.</p>
      )}

      {error && (
        <p role="alert" className="mt-3 rounded-md border border-red-200 bg-red-50 px-3 py-2 text-[12.5px] text-red-700">
          {error}
        </p>
      )}

      {MockUserPicker && pickerOpen ? (
        <Suspense fallback={null}>
          <MockUserPicker returnTo={returnTo} onCancel={() => setPickerOpen(false)} />
        </Suspense>
      ) : (
        <div className="mt-6">
          <p className="text-[10px] font-semibold tracking-[0.18em] text-slate-400 uppercase">Module access includes</p>
          <ul className="mt-3 flex list-none flex-col gap-2.5 pl-0">
            {MODULES.map((module) => (
              <li key={module} className="flex items-center gap-3 text-[13.5px] text-slate-600">
                <span className="flex size-5 shrink-0 items-center justify-center rounded-full border border-brand-green/30 bg-brand-green/10 text-brand-green">
                  <CheckIcon className="size-3" />
                </span>
                {module}
              </li>
            ))}
          </ul>
        </div>
      )}

      <p className="mt-auto flex items-center gap-2 border-t border-slate-100 pt-4 text-[11.5px] text-slate-400">
        <ShieldIcon className="size-3.5 shrink-0 text-user-meta" />
        No password required · Azure MFA protected · SLCERT Compliant
      </p>
    </div>
  )
}
