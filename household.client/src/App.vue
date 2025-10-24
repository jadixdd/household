<script setup>
  import { RouterLink, RouterView } from 'vue-router';
  import { ref, computed } from 'vue';

  // Заглушка для статуса авторизации (замените на реальную логику позже)
  const isAuthenticated = ref(false);

  const userAvatar = computed(() => {
    return isAuthenticated.value ? 'https://via.placeholder.com/40' : null; // Замените на реальный URL аватара
  });
</script>

<template>
  <header>
    <!-- <img alt="Household Logo" class="logo" src="./assets/logo.png" width="200" height="125" /> -->

    <div class="wrapper">
      <div class="user-section">
        <template v-if="isAuthenticated">
          <img v-if="userAvatar"
               :src="userAvatar"
               alt="User Avatar"
               class="avatar"
               @click="toggleUserMenu" />
        </template>
        <template v-else>
          <RouterLink to="/login" class="login-button">Войти</RouterLink>
        </template>
      </div>
    </div>
  </header>

  <main>
    <RouterView />
  </main>
</template>

<style scoped>
  header {
    line-height: 1.5;
    background-color: #ffffff;
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 10px 20px;
  }

  .logo {
    display: block;
  }

  .wrapper {
    display: flex;
    align-items: center;
  }

  .user-section {
    margin-left: 20px;
  }

  .avatar {
    width: 40px;
    height: 40px;
    border-radius: 50%;
    cursor: pointer;
    transition: transform 0.3s;
  }

    .avatar:hover {
      transform: scale(1.1);
    }

  .login-button {
    padding: 0.5rem 1rem;
    background-color: #2e7d32;
    color: white;
    border-radius: 20px;
    text-decoration: none;
    transition: background-color 0.3s;
  }

    .login-button:hover {
      background-color: #1b5e20;
    }

  @media (min-width: 1024px) {
    header {
      padding-right: calc(var(--section-gap) / 2);
    }

    .logo {
      margin-right: 2rem;
    }

    .wrapper {
      flex-wrap: nowrap;
    }
  }
</style>
