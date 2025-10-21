'use client';

import { useEffect, useState, useRef } from 'react';
import { useRouter, useSearchParams } from 'next/navigation';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/Card';
import { Button } from '@/components/ui/Button';
import { LoadingSpinner } from '@/components/ui/LoadingSpinner';
import { Toast, useToast } from '@/components/ui/Toast';
import { ErrorMessage } from '@/components/ui/ErrorMessage';
import { api } from '@/lib/api';
import { formatCurrency, formatDate, formatCPF, STATUS_COLORS } from '@/lib/utils';
import { AlunoComParcelasDto, ParcelaDto } from '@/types';

export default function ResponsavelPage() {
  const router = useRouter();
  const searchParams = useSearchParams();
  const alunoId = searchParams.get('alunoId');
  
  const { toasts, showToast, removeToast } = useToast();
  const [aluno, setAluno] = useState<AlunoComParcelasDto | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [pagandoParcela, setPagandoParcela] = useState<number | null>(null);
  const [loadingSair, setLoadingSair] = useState(false);
  const [showPagamentoModal, setShowPagamentoModal] = useState(false);
  const [parcelaParaPagar, setParcelaParaPagar] = useState<ParcelaDto | null>(null);
  const [observacoes, setObservacoes] = useState('');
  const hasLoadedRef = useRef(false);

  useEffect(() => {
    if (alunoId && !hasLoadedRef.current) {
      hasLoadedRef.current = true;
      carregarParcelas();
    }
  }, [alunoId]);

  const carregarParcelas = async () => {
    if (!alunoId) return;

    try {
      setLoading(true);
      setError(null);
      const data = await api.getParcelasPorAluno(parseInt(alunoId));
      setAluno(data);
    } catch (error) {
      const errorMessage = error instanceof Error ? error.message : 'Erro ao carregar parcelas';
      setError(errorMessage);
      showToast(errorMessage, 'error');
      console.error(error);
    } finally {
      setLoading(false);
    }
  };

  const abrirModalPagamento = (parcela: ParcelaDto) => {
    setParcelaParaPagar(parcela);
    setObservacoes('');
    setShowPagamentoModal(true);
  };

  const confirmarPagamento = async () => {
    if (!parcelaParaPagar) return;

    try {
      setPagandoParcela(parcelaParaPagar.id);
      await api.marcarParcelaPaga(parcelaParaPagar.id, {
        dataPagamento: new Date().toISOString(),
        observacoes: observacoes || undefined,
      });
      
      showToast('Parcela marcada como paga com sucesso!', 'success');
      setShowPagamentoModal(false);
      setParcelaParaPagar(null);
      await carregarParcelas();
    } catch (error) {
      showToast('Erro ao marcar parcela como paga', 'error');
      console.error(error);
    } finally {
      setPagandoParcela(null);
    }
  };

  const handleSair = () => {
    setLoadingSair(true);
    router.push('/');
  };

  if (!alunoId) {
    return (
      <div className="min-h-screen bg-gray-50 flex items-center justify-center">
        <Card>
          <CardContent>
            <p className="text-red-600">ID do aluno não informado</p>
            <Button onClick={() => router.push('/')} className="mt-4">
              Voltar ao Login
            </Button>
          </CardContent>
        </Card>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50 p-4 md:p-8">
      {/* Toasts */}
      {toasts.map((toast) => (
        <Toast
          key={toast.id}
          message={toast.message}
          type={toast.type}
          onClose={() => removeToast(toast.id)}
        />
      ))}

      {/* Modal de Confirmação de Pagamento */}
      {showPagamentoModal && parcelaParaPagar && (
        <div className="fixed inset-0 bg-black bg-opacity-50 flex items-center justify-center z-50 p-4">
          <Card className="w-full max-w-md">
            <CardHeader>
              <CardTitle>Confirmar Pagamento</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="space-y-4">
                <div>
                  <p className="text-sm text-gray-600">Parcela</p>
                  <p className="font-semibold text-gray-900">{parcelaParaPagar.numeroParcela}</p>
                </div>
                <div>
                  <p className="text-sm text-gray-600">Valor</p>
                  <p className="text-2xl font-bold text-green-700">
                    {formatCurrency(parcelaParaPagar.valor)}
                  </p>
                </div>
                <div>
                  <p className="text-sm text-gray-600">Vencimento</p>
                  <p className="font-medium text-gray-900">{formatDate(parcelaParaPagar.dataVencimento)}</p>
                </div>
                <div>
                  <label className="block text-sm font-medium text-gray-700 mb-2">
                    Observações (opcional)
                  </label>
                  <textarea
                    value={observacoes}
                    onChange={(e) => setObservacoes(e.target.value)}
                    className="w-full px-4 py-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-green-500 focus:border-transparent placeholder:text-gray-500 text-gray-900"
                    rows={3}
                    placeholder="Ex: Pagamento via PIX, Comprovante #123456"
                    maxLength={1000}
                  />
                </div>
                <div className="flex gap-3">
                  <Button
                    onClick={confirmarPagamento}
                    variant="success"
                    className="flex-1"
                    disabled={pagandoParcela !== null}
                  >
                    {pagandoParcela ? 'Processando...' : 'Confirmar Pagamento'}
                  </Button>
                  <Button
                    onClick={() => {
                      setShowPagamentoModal(false);
                      setParcelaParaPagar(null);
                    }}
                    variant="secondary"
                    disabled={pagandoParcela !== null}
                  >
                    Cancelar
                  </Button>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>
      )}

      {/* Header */}
      <div className="max-w-5xl mx-auto mb-6">
        <div className="flex justify-between items-center">
          <div>
            <h1 className="text-3xl font-bold text-gray-800">Minhas Parcelas</h1>
            <p className="text-gray-600 mt-1">Visualize e gerencie seus pagamentos</p>
          </div>
          <Button onClick={handleSair} variant="secondary" disabled={loadingSair}>
            {loadingSair ? (
              <div className="flex items-center justify-center gap-2">
                <div className="animate-spin rounded-full h-4 w-4 border-b-2 border-gray-600"></div>
                <span>Saindo...</span>
              </div>
            ) : (
              'Sair'
            )}
          </Button>
        </div>
      </div>

      <div className="max-w-5xl mx-auto">
        {loading ? (
          <Card>
            <CardContent>
              <LoadingSpinner />
            </CardContent>
          </Card>
        ) : error ? (
          <Card>
            <CardContent>
              <ErrorMessage
                title="Erro ao Conectar"
                message={error}
                onRetry={carregarParcelas}
              />
            </CardContent>
          </Card>
        ) : !aluno ? (
          <Card>
            <CardContent>
              <p className="text-red-600 text-center py-8">
                Aluno não encontrado
              </p>
            </CardContent>
          </Card>
        ) : (
          <div className="space-y-6">
            {/* Informações do Aluno */}
            <Card>
              <CardHeader>
                <CardTitle>Informações do Aluno</CardTitle>
              </CardHeader>
              <CardContent>
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                  <div>
                    <p className="text-sm text-gray-600">Nome</p>
                    <p className="font-semibold text-gray-800">{aluno.nome}</p>
                  </div>
                  <div>
                    <p className="text-sm text-gray-600">CPF</p>
                    <p className="font-semibold text-gray-800">{formatCPF(aluno.cpf)}</p>
                  </div>
                  <div>
                    <p className="text-sm text-gray-600">Email</p>
                    <p className="font-semibold text-gray-800">{aluno.email}</p>
                  </div>
                </div>
              </CardContent>
            </Card>

            {/* Resumo Financeiro */}
            <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
              <Card className="bg-green-50">
                <CardContent className="pt-6">
                  <p className="text-sm text-gray-600 mb-1">Total Pago</p>
                  <p className="text-3xl font-bold text-green-700">
                    {formatCurrency(aluno.totalPago)}
                  </p>
                  <p className="text-sm text-gray-600 mt-2">
                    {aluno.quantidadeParcelasPagas} parcelas pagas
                  </p>
                </CardContent>
              </Card>

              <Card className="bg-yellow-50">
                <CardContent className="pt-6">
                  <p className="text-sm text-gray-600 mb-1">Total Pendente</p>
                  <p className="text-3xl font-bold text-yellow-700">
                    {formatCurrency(aluno.totalPendente)}
                  </p>
                  <p className="text-sm text-gray-600 mt-2">
                    {aluno.quantidadeParcelasPendentes} parcelas pendentes
                  </p>
                </CardContent>
              </Card>

              <Card className="bg-blue-50">
                <CardContent className="pt-6">
                  <p className="text-sm text-gray-600 mb-1">Total Geral</p>
                  <p className="text-3xl font-bold text-blue-700">
                    {formatCurrency(aluno.totalGeral)}
                  </p>
                  <p className="text-sm text-gray-600 mt-2">
                    {aluno.parcelas.length} parcelas no total
                  </p>
                </CardContent>
              </Card>
            </div>

            {/* Lista de Parcelas */}
            <Card>
              <CardHeader>
                <CardTitle>Minhas Parcelas</CardTitle>
              </CardHeader>
              <CardContent>
                <div className="space-y-3">
                  {aluno.parcelas.map((parcela) => (
                    <div
                      key={parcela.id}
                      className="p-4 border border-gray-200 rounded-lg hover:bg-gray-50"
                    >
                      <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-3">
                        <div className="flex-1">
                          <div className="flex items-center gap-3 mb-2">
                            <span className="font-semibold text-gray-800">
                              Parcela {parcela.numeroParcela}
                            </span>
                            <span
                              className={`px-2 py-1 rounded text-xs font-semibold ${
                                STATUS_COLORS[parcela.status]
                              }`}
                            >
                              {parcela.status}
                            </span>
                          </div>
                          <p className="text-sm text-gray-600">
                            Vencimento: {formatDate(parcela.dataVencimento)}
                          </p>
                          {parcela.dataPagamento && (
                            <p className="text-sm text-green-600">
                              Pago em: {formatDate(parcela.dataPagamento)}
                            </p>
                          )}
                          {parcela.observacoes && (
                            <p className="text-sm text-gray-500 mt-1">
                              Obs: {parcela.observacoes}
                            </p>
                          )}
                        </div>
                        <div className="flex items-center gap-4">
                          <p className="text-2xl font-bold text-gray-800">
                            {formatCurrency(parcela.valor)}
                          </p>
                          {parcela.status !== 'Paga' && (
                            <Button
                              onClick={() => abrirModalPagamento(parcela)}
                              variant="success"
                              size="sm"
                              disabled={pagandoParcela !== null}
                            >
                              Pagar
                            </Button>
                          )}
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              </CardContent>
            </Card>
          </div>
        )}
      </div>
    </div>
  );
}
