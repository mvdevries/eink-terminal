export function deviceLink(deviceId: string): string {
  return `/device/${deviceId}`;
}

export function scheduleLink(deviceId: string): string {
  return `${deviceLink(deviceId)}/schedule`;
}

export function dayPlansLink(deviceId: string): string {
  return `${scheduleLink(deviceId)}/day-plans`;
}

export function blockLink(deviceId: string, blockId: string): string {
  return `${scheduleLink(deviceId)}/blocks/${blockId}`;
}

export function addSlideLink(deviceId: string, blockId: string): string {
  return `${blockLink(deviceId, blockId)}/slides/new`;
}
