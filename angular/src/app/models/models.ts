export interface LoginModel {
  login: string;
  password: string;
}

export interface RegisterModel {
  username: string;
  email: string;
  password: string;
}

export enum Role {
  User = 0,
  Admin = 1,
}

export interface UserDto {
  id: string;
  email?: string;
  username?: string;
  role: Role;
  createdAt?: string;
  updatedAt?: string;
}

export interface TemplateDto {
  id: string;
  title?: string;
  description?: string;
  content?: string;
  fieldsJson?: string;
  createdAt?: string;
  updatedAt?: string;
}

export interface TemplateCreateRequest {
  title?: string;
  description?: string;
  content?: string;
  fieldsJson?: string;
}

export interface TemplateUpdateRequest {
  id: string;
  title?: string;
  description?: string;
  content?: string;
  fieldsJson?: string;
}

export interface DocumentDto {
  id: string;
  userId: string;
  templateId: string;
  templateContent?: string;
  dataJson?: string;
  name?: string;
  createdAt: string;
  updatedAt: string;
}

export interface DocumentCreateRequest {
  userId: string;
  templateId: string;
  dataJson?: string;
  name?: string;
}

export interface DocumentUpdateRequest {
  id: string;
  userId: string;
  name?: string;
  dataJson?: string;
}

export interface UserRoleUpdateModel {
  userId: string;
  newRole: Role;
}

export interface TemplateField {
  name: string;
  label: string;
  type?: string;
}
