export interface SystemLog {
  id: number;
  userId?: number;
  username?: string;
  action: string;
  message: string;
  ipAddress?: string;
  timestamp: string;
}