/* One icon from the shared sprite (public/icons/sprite.svg, the same file as Subapp 1's), by its symbol id,
   for example "calendar". Decorative: the text or aria-label of the surrounding control names it. */
export default function Icon({ name }: { name: string }) {
  return (
    <svg className="icon" aria-hidden="true" focusable="false">
      <use href={`/icons/sprite.svg#${name}`} />
    </svg>
  )
}
