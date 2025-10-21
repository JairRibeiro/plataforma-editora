// DTOs correspondentes aos tipos da API

export interface EscolaDto {
  id: number;
  nome: string;
  cnpj: string;
  endereco: string;
  telefone: string;
  dataCadastro: string;
}

export interface ParcelaDto {
  id: number;
  numeroParcela: number;
  valor: number;
  dataVencimento: string;
  dataPagamento: string | null;
  status: 'Paga' | 'Pendente' | 'Vencida';
  observacoes: string | null;
  nomeAluno: string;
  alunoId: number;
}

export interface EscolaComMensalidadesDto {
  id: number;
  nome: string;
  cnpj: string;
  totalPago: number;
  totalPendente: number;
  totalGeral: number;
  quantidadeParcelasPagas: number;
  quantidadeParcelasPendentes: number;
  parcelas: ParcelaDto[];
}

export interface AlunoComParcelasDto {
  id: number;
  nome: string;
  cpf: string;
  email: string;
  totalPago: number;
  totalPendente: number;
  totalGeral: number;
  quantidadeParcelasPagas: number;
  quantidadeParcelasPendentes: number;
  parcelas: ParcelaDto[];
}

export interface AlunoDto {
  id: number;
  nome: string;
  cpf: string;
  email: string;
  telefone: string;
  dataNascimento: string;
  dataMatricula: string;
  escolaId: number;
  escolaNome: string;
}

export interface MarcarParcelaPagaRequest {
  dataPagamento: string;
  observacoes?: string;
}

export interface ApiResponse<T> {
  data: T;
  message: string;
  success: boolean;
  errors?: string[];
}

export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPrevious: boolean;
  hasNext: boolean;
}

export interface PaginationParameters {
  pageNumber?: number;
  pageSize?: number;
}

export type UserProfile = 'administrador' | 'responsavel';

export interface UserSession {
  profile: UserProfile;
  userId?: number; // ID do aluno, usado quando profile = 'responsavel'
  name?: string;
}
