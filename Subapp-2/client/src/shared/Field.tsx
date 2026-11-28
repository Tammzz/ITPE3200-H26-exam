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
  kind?: 'text' | 'password' | 'select' | 'textarea'
  inputType?: 'text' | 'email' // Another text input type, such as email
  autoComplete?: string
  options?: FieldOption[] // For a select. Include an empty option first when the field may be left blank
  disabled?: boolean
  icon?: string // A sprite icon inside a select on the left, as the Date fields have ("calendar")
}

/* Form field (Figma Input field and Input / Multiline field), as Subapp 1's Field editor template: label, control
   and validation message. The message is tied to the control with aria-describedby, so screen readers read the
   error with the field. It always exists, and is hidden while empty, as MVC renders it. */
export default function Field({
  id, label, value, onChange, error, kind = 'text', inputType = 'text', autoComplete, options = [], disabled, icon,
}: FieldProps) {
  const errorId = `${id}-error`
  const control = {
    id,
    name: id,
    className: `field-control${error ? ' input-validation-error' : ''}`,
    value,
    onChange: (event: ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) => onChange(event.target.value),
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
        <div className={`field-select${icon ? ' field-has-icon' : ''}`}>
          {icon && <span className="field-icon"><Icon name={icon} /></span>}
          <select {...control}>
            {options.map(option => (
              <option key={option.value} value={option.value}>{option.label}</option>
            ))}
          </select>
          <Icon name="dropdown" />
        </div>
      ) : kind === 'textarea' ? (
        // Three lines high at every width, as in Subapp 1. The height follows from the rows and the line height.
        <textarea {...control} rows={3} />
      ) : (
        <input {...control} type={kind === 'password' ? 'password' : inputType} />
      )}
      <span className={`field-error ${error ? 'field-validation-error' : 'field-validation-valid'}`} id={errorId}>
        {error}
      </span>
    </div>
  )
}
