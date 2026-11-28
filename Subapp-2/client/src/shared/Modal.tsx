import { useEffect, type ReactNode } from 'react'
import { createPortal } from 'react-dom'
import { useModalOpen } from './Layout'

/* Modal overlay (Figma Panel / Modal overlay), as Subapp 1's dialogs: the backdrop over the window with the
   dialog centred. It is placed outside <main>, so it stays usable while the header and page behind are inert.
   Escape does what the dialog's Keep button does. The title names the dialog and takes focus (MessagePanel). */
export default function Modal({ titleId, onClose, children }: { titleId: string; onClose: () => void; children: ReactNode }) {
  useModalOpen(true)

  useEffect(() => {
    function closeOnEscape(event: KeyboardEvent) {
      if (event.key === 'Escape') onClose()
    }
    document.addEventListener('keydown', closeOnEscape)
    return () => document.removeEventListener('keydown', closeOnEscape)
  }, [onClose])

  return createPortal(
    <div className="modal-overlay">
      <div className="modal-dialog" role="dialog" aria-modal="true" aria-labelledby={titleId}>
        {children}
      </div>
    </div>,
    document.body,
  )
}
