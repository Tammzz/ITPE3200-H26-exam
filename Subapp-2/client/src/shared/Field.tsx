import type { ChangeEvent } from 'react'
import Icon from './Icon'

export interface FieldOption {
  value: string
  label: string
}

interface FieldProps {
  id: string
  label: string
  value: string
  onChange: (value: string) => void
  error?: string
  kind?: 'text' | 'password' | 'select'
  inputType?: 'text' | 'email' // Another text input type, such as email
  autoComplete?: string
  options?: FieldOption[] // For a select. Include an empty option first when the field may be left blank
  disabled?: boolean
}

/* Form field (Figma Input field), as Subapp 1's Field editor template: label, control and validation message.
   The message is tied to the control with aria-describedby, so screen readers read the error with the field.
   It always exists, and is hidden while empty, as MVC renders it. */
export default function Field({
  id, label, value, onChange, error, kind = 'text', inputType = 'text', autoComplete, options = [], disabled,
}: FieldProps) {
  const errorId = `${id}-error`
  const control = {
    id,
    name: id,
    className: `field-control${error ? ' input-validation-error' : ''}`,
    value,
    onChange: (event: ChangeEvent<HTMLInputElement | HTMLSelectElement>) => onChange(event.target.value),
    'aria-describedby': errorId,
    'aria-invalid': error ? true : undefined,
    autoComplete,
    disabled,
  }

  return (
    <div className="field">
      <label className="field-label" htmlFor={id}>{label}</label>
      {kind === 'select' ? (
        // Native select with the library's dropdown caret drawn over its right edge.
        <div className="field-select">
          <select {...control}>
            {options.map(option => (
              <option key={option.value} value={option.value}>{option.label}</option>
            ))}
          </select>
          <Icon name="dropdown" />
        </div>
      ) : (
        <input {...control} type={kind === 'password' ? 'password' : inputType} />
      )}
      <span className={`field-error ${error ? 'field-validation-error' : 'field-validation-valid'}`} id={errorId}>
        {error}
      </span>
    </div>
  )
}
