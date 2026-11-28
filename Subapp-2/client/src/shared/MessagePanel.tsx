import { Fragment, useEffect, useRef, type ReactNode } from 'react'

export type MessagePanelType = 'status' | 'empty' | 'dialog'

interface MessagePanelProps {
  type: MessagePanelType
  title: string
  description: string
  headingLevel?: 1 | 2 | 3 // The title is the page heading on the error pages and a sub-heading elsewhere
  details?: string[] // Lines above the description, such as the booking a dialog is about
  titleId?: string // Names a dialog through aria-labelledby
  focusTitle?: boolean // A dialog's title takes focus when it opens
  actions?: ReactNode // The primary button first, then the secondary one
}

const typeClass: Record<MessagePanelType, string> = {
  status: 'message-panel-status',
  empty: 'message-panel-empty',
  dialog: 'message-panel-dialog',
}

/* Message panel (Figma Panel / Message), as Subapp 1's _MessagePanel: empty states, the error pages and the
   confirmation dialogs. The actions are passed in, because they are links on some pages and buttons on others. */
export default function MessagePanel({
  type, title, description, headingLevel = 2, details = [], titleId, focusTitle, actions,
}: MessagePanelProps) {
  const titleRef = useRef<HTMLHeadingElement>(null)
  const Heading = `h${headingLevel}` as 'h1' | 'h2' | 'h3'

  useEffect(() => {
    if (focusTitle) titleRef.current?.focus()
  }, [focusTitle])

  return (
    <div className={`message-panel ${typeClass[type]}`}>
      <Heading className="message-panel-title" id={titleId} ref={titleRef} tabIndex={focusTitle ? -1 : undefined}>
        {title}
      </Heading>
      <div className="message-panel-body">
        {details.length > 0 && (
          /* The lines in one paragraph with a break between them, the same markup as Subapp 1's _MessagePanel. */
          <p>
            {details.map((line, i) => (
              <Fragment key={i}>
                {i > 0 && <br />}
                {line}
              </Fragment>
            ))}
          </p>
        )}
        <p>{description}</p>
      </div>
      {actions && <div className="message-panel-actions">{actions}</div>}
    </div>
  )
}
