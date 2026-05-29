export const messages = {
  appName: 'Inventário Comercial',
  nav: {
    categories: 'Categorias',
    products: 'Produtos'
  },
  common: {
    cancel: 'Cancelar',
    save: 'Salvar',
    edit: 'Editar',
    delete: 'Excluir',
    actions: 'Ações',
    loading: 'Carregando...',
    empty: 'Nenhum registro encontrado.',
    confirm: 'Confirmar',
    unexpectedError: 'Ocorreu um erro inesperado.'
  },
  categories: {
    title: 'Categorias',
    subtitle: 'Gerencie as categorias do catálogo',
    new: 'Nova categoria',
    createTitle: 'Nova categoria',
    editTitle: 'Editar categoria',
    deleteConfirm: (name: string) =>
      `Deseja realmente excluir a categoria "${name}"?`,
    fields: {
      name: 'Nome',
      description: 'Descrição'
    },
    empty: 'Nenhuma categoria cadastrada.'
  },
  products: {
    title: 'Produtos',
    subtitle: 'Gerencie os produtos do catálogo',
    new: 'Novo produto',
    createTitle: 'Novo produto',
    editTitle: 'Editar produto',
    deleteConfirm: (name: string) =>
      `Deseja realmente excluir o produto "${name}"?`,
    fields: {
      name: 'Nome',
      description: 'Descrição',
      price: 'Preço',
      category: 'Categoria'
    },
    empty: 'Nenhum produto cadastrado.',
    noCategories: 'Cadastre uma categoria antes de adicionar produtos.'
  }
}

const apiErrorMap: Record<string, string> = {
  'Cannot delete a category that has linked products.':
    'Não é possível excluir uma categoria que possua produtos vinculados.',
  'Category not found.': 'Categoria não encontrada.',
  'Product not found.': 'Produto não encontrado.',
  'The specified category does not exist.': 'A categoria informada não existe.',
  'The Name field is required.': 'O campo Nome é obrigatório.',
  'The Name field must be at least 5 characters long.':
    'O campo Nome deve possuir no mínimo 5 caracteres.'
}

export function translateApiMessage(message: string): string {
  return apiErrorMap[message] ?? message
}

export function translateApiErrors(errors: Record<string, string[]>): string {
  return Object.values(errors)
    .flat()
    .map(translateApiMessage)
    .join(' ')
}
