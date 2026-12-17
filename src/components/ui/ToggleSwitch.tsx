export interface ToggleSwitchProps {
  checked: boolean
  onChange: (checked: boolean) => void
  onLabel?: string
  offLabel?: string
  disabled?: boolean
  'aria-label': string
  'aria-describedby'?: string
}

export default function ToggleSwitch({
  checked,
  onChange,
  onLabel = 'YES',
  offLabel = 'NO',
  disabled = false,
  'aria-label': ariaLabel,
  'aria-describedby': ariaDescribedBy,
}: ToggleSwitchProps) {
  const label = <span className="flex-1 text-center">{checked ? onLabel : offLabel}</span>

  const knob = (
    <span
      aria-hidden="true"
      className={`flex size-5 shrink-0 items-center justify-center rounded-[5px] ${checked ? 'bg-success-strong' : 'bg-navy'}`}
    >
      <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth={4} className="size-3 text-card">
        <path d={checked ? 'M5 12.5l4.5 4.5L19 7.5' : 'M6 6l12 12M18 6L6 18'} />
      </svg>
    </span>
  )

  return (
    <button
      type="button"
      role="switch"
      aria-checked={checked}
      aria-label={ariaLabel}
      aria-describedby={ariaDescribedBy}
      disabled={disabled}
      onClick={() => onChange(!checked)}
      className={[
        'inline-flex h-7.5 w-15.5 shrink-0 cursor-pointer items-center rounded-lg border-2 px-0.75 font-inter text-xs font-bold transition-colors',
        'focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent',
        'disabled:cursor-not-allowed disabled:opacity-50',
        checked ? 'border-success-strong bg-success-soft text-success-strong' : 'border-navy bg-card text-navy',
      ].join(' ')}
    >
      {checked ? (
        <>
          {label}
          {knob}
        </>
      ) : (
        <>
          {knob}
          {label}
        </>
      )}
    </button>
  )
}
