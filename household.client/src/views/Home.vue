<template>
  <div class="home-container">
    <div class="home-box">
      <h1>Добро пожаловать на Household</h1>
      <p>Это общая информация о проекте. Здесь вы можете узнать о целях и возможностях приложения.</p>
      <button @click="$router.push('/login')">Перейти к авторизации</button>
    </div>
  </div>
</template>

<script>
  export default {
    name: 'Home'
  }
</script>

<style scoped>
  .home-container {
    display: flex;
    justify-content: center;
    align-items: center;
    height: 100vh;
  }

  .home-box {
    background: rgba(255, 255, 255, 0.8);
    padding: 2rem;
    border-radius: 20px;
    width: 400px;
    text-align: center;
    box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
  }
</style>
