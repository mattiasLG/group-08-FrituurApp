import { LocalizedText } from '../i18n/language';

export type TicketStatus = 'Waiting' | 'Preparing' | 'Done';

export type Portion = 'small' | 'medium' | 'large';

export interface TicketItem {
  lineNumber: number;
  productId: string;
  name: LocalizedText;
  quantity: number;
  portion: Portion | null;
  extras: string[];
  without: string[];
  note: string | null;
}

export interface Ticket {
  id: string;
  orderId: string;
  orderNumber: number;
  status: TicketStatus;
  version: number;
  createdAtUtc: string;
  startedAtUtc: string | null;
  completedAtUtc: string | null;
  items: TicketItem[];
}
