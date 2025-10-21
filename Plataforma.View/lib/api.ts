import { 
  ApiResponse, 
  EscolaDto, 
  EscolaComMensalidadesDto, 
  AlunoComParcelasDto,
  AlunoDto,
  ParcelaDto,
  MarcarParcelaPagaRequest,
  PagedResult,
  PaginationParameters
} from '@/types';

const API_BASE_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5190/api';

export class ApiError extends Error {
  constructor(
    message: string,
    public statusCode?: number,
    public isNetworkError: boolean = false
  ) {
    super(message);
    this.name = 'ApiError';
  }
}

async function handleResponse<T>(response: Response): Promise<ApiResponse<T>> {
  if (!response.ok) {
    const errorData = await response.json().catch(() => ({ message: 'Erro na requisição' }));
    throw new ApiError(
      errorData.message || `Erro: ${response.status}`,
      response.status
    );
  }
  return response.json();
}

async function fetchWithErrorHandling(url: string, options?: RequestInit): Promise<Response> {
  try {
    const response = await fetch(url, options);
    return response;
  } catch (error) {
    // Erro de rede - API provavelmente não está rodando
    throw new ApiError(
      'Não foi possível conectar à API. ' +
      'Verifique se o backend está rodando em http://localhost:5190',
      undefined,
      true
    );
  }
}

export const api = {
  // Endpoints de Escola (Administrador)
  async getEscolas(): Promise<EscolaDto[]> {
    const response = await fetchWithErrorHandling(`${API_BASE_URL}/Escola`);
    const result = await handleResponse<EscolaDto[]>(response);
    return result.data;
  },

  async getEscolasPaginado(params?: PaginationParameters): Promise<PagedResult<EscolaDto>> {
    const queryParams = new URLSearchParams({
      PageNumber: (params?.pageNumber || 1).toString(),
      PageSize: (params?.pageSize || 10).toString(),
    });
    const response = await fetchWithErrorHandling(`${API_BASE_URL}/Escola/paginado?${queryParams}`);
    const result = await handleResponse<PagedResult<EscolaDto>>(response);
    return result.data;
  },

  async getMensalidadesPorEscola(escolaId: number): Promise<EscolaComMensalidadesDto> {
    const response = await fetchWithErrorHandling(`${API_BASE_URL}/Escola/${escolaId}/mensalidades`);
    const result = await handleResponse<EscolaComMensalidadesDto>(response);
    return result.data;
  },

  // Endpoints de Parcela (Responsável)
  async getParcelasPorAluno(alunoId: number): Promise<AlunoComParcelasDto> {
    const response = await fetchWithErrorHandling(`${API_BASE_URL}/Parcela/aluno/${alunoId}`);
    const result = await handleResponse<AlunoComParcelasDto>(response);
    return result.data;
  },

  async marcarParcelaPaga(parcelaId: number, request: MarcarParcelaPagaRequest): Promise<ParcelaDto> {
    const response = await fetchWithErrorHandling(`${API_BASE_URL}/Parcela/${parcelaId}/marcar-paga`, {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(request),
    });
    const result = await handleResponse<ParcelaDto>(response);
    return result.data;
  },

  // Endpoints de Aluno (Autocomplete)
  async buscarAlunos(termo: string): Promise<Array<{ id: number; nome: string; cpf: string; escola: string }>> {
    // Validação de entrada
    if (!termo || typeof termo !== 'string') {
      return [];
    }

    // Se termo vazio ou menor que 2 caracteres, retorna array vazio
    const termoTrimmed = termo.trim();
    if (termoTrimmed.length < 2) {
      return [];
    }

    const response = await fetchWithErrorHandling(
      `${API_BASE_URL}/Aluno/buscar?termo=${encodeURIComponent(termoTrimmed)}`
    );
    
    const result = await handleResponse<AlunoDto[]>(response);
    
    // Mapeia AlunoDto para o formato esperado pelo Autocomplete
    return result.data.map(aluno => ({
      id: aluno.id,
      nome: aluno.nome,
      cpf: aluno.cpf,
      escola: aluno.escolaNome || ''
    }));
  },

  // Endpoint para listar todos os alunos (usado para lista inicial do autocomplete)
  async listarAlunos(): Promise<Array<{ id: number; nome: string; cpf: string; escola: string }>> {
    const response = await fetchWithErrorHandling(`${API_BASE_URL}/Aluno`);
    const result = await handleResponse<AlunoDto[]>(response);
    
    // Mapeia AlunoDto para o formato esperado pelo Autocomplete
    return result.data.map(aluno => ({
      id: aluno.id,
      nome: aluno.nome,
      cpf: aluno.cpf,
      escola: aluno.escolaNome || ''
    }));
  },

  // Endpoint paginado de alunos
  async listarAlunosPaginado(params?: PaginationParameters): Promise<PagedResult<AlunoDto>> {
    const queryParams = new URLSearchParams({
      PageNumber: (params?.pageNumber || 1).toString(),
      PageSize: (params?.pageSize || 10).toString(),
    });
    const response = await fetchWithErrorHandling(`${API_BASE_URL}/Aluno/paginado?${queryParams}`);
    const result = await handleResponse<PagedResult<AlunoDto>>(response);
    return result.data;
  },
};
