export interface User {
  id: number;
  email: string;
  username: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  profileImageUrl?: string;
  createdAt: string;
}

export interface UserSummary {
  id: number;
  username: string;
  profileImageUrl?: string;
}

export interface UpdateUserRequest {
  username: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
  profileImageUrl?: string;
}

