import { useId, useState } from 'react'
import Button from '../../../../components/ui/Button'
import Dialog from '../../../../components/ui/Dialog'
import type { Trip } from '../../../../types/dailyTrip'

export interface TripRemarkDialogProps {
  trip: Trip
  remark: string | null
  required: boolean
  readOnly: boolean
  maxLength: number
  onSave: (remark: string | null) => void
  onClose: () => void
}

export default function TripRemarkDialog({
  trip,
  remark,
  required,
  readOnly,
  maxLength,
  onSave,
  onClose,
}: TripRemarkDialogProps) {
  const [text, setText] = useState(remark ?? '')
  const textareaId = useId()
  const hintId = useId()

  return (
    <Dialog
      open
      onClose={onClose}
      title={readOnly ? 'Trip remark' : 'Add remark'}
      footer={
        readOnly ? (
          <Button variant="secondary" onClick={onClose}>
            Close
          </Button>
        ) : (
          <>
            <Button variant="secondary" onClick={onClose}>
              Cancel
            </Button>
            <Button variant="navy" onClick={() => onSave(text.trim() || null)}>
              Save remark
            </Button>
          </>
        )
      }
    >
      <div className="flex flex-col gap-3">
        <p>
          Trip {trip.startTime} – {trip.endTime}: {trip.startLocation} → {trip.endLocation}
        </p>
        <label htmlFor={textareaId} className="text-sm font-bold tracking-wide text-label uppercase">
          Remark
        </label>
        <textarea
          id={textareaId}
          value={text}
          onChange={(event) => setText(event.target.value)}
          readOnly={readOnly}
          maxLength={maxLength}
          rows={4}
          aria-describedby={hintId}
          className="block w-full resize-y rounded-xl border border-field-border bg-field-bg px-4 py-3 font-inter text-sm text-heading outline-none focus-visible:border-navy focus-visible:ring-2 focus-visible:ring-navy/15"
        />
        <div id={hintId} className="flex justify-between gap-3 text-xs text-muted-text">
          <span className={required ? 'font-semibold text-danger-text' : ''}>
            {required ? 'Required: this out-of-hours trip is set to NO.' : 'Optional.'}
          </span>
          <span>
            {text.length}/{maxLength}
          </span>
        </div>
      </div>
    </Dialog>
  )
}
