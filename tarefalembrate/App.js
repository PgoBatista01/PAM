import {StyleSheet, Text, View, SafeAreaView, FlatList, TouchableOpacity, Modal, TextInput, Animated, Platform, Alert, Image, } from "react-native";
import React, { useState, useEffect, useRef } from "react";
import AsyncStorage from "@react-native-async-storage/async-storage";
import * as Notifications from "expo-notifications";
import { Ionicons } from "@expo/vector-icons";

// PAULA GONÇALVES BATISTA

Notifications.setNotificationHandler({
  handleNotification: async () => ({
    shouldShowBanner: true,
    shouldShowList: true,
    shouldPlaySound: true,
    shouldSetBadge: false,
  }),
});

export default function App() {
  const [tasks, setTasks] = useState([]);
  const [modal, setModal] = useState(false);
  const [title, setTitle] = useState("");
  const [realm, setRealm] = useState("Plano Terreno");
  const [date, setDate] = useState("");
  const [time, setTime] = useState("");
  const [toast, setToast] = useState("");
  const top = useRef(new Animated.Value(-80)).current;

  const realms = [
    {
      name: "Plano Terreno",
      original: "Earthrealm",
      image: require("./assets/plano_terreno.png"),
    },
    {
      name: "Exoterra",
      original: "Outworld",
      image: require("./assets/exoterra.png"),
    },
    {
      name: "Submundo",
      original: "Netherrealm",
      image: require("./assets/submundo.png"),
    },
    {
      name: "Edenia",
      original: "Edenia",
      image: require("./assets/edenia.png"),
    },
    {
      name: "Seido",
      original: "Orderrealm",
      image: require("./assets/seido.png"),
    },
    {
      name: "Reino do Caos",
      original: "Chaosrealm",
      image: require("./assets/chaosrealm.png"),
    },
  ];

  useEffect(() => {
    async function load() {
      try {
        const data = await AsyncStorage.getItem("@kronika_tasks");

        if (data) {
          setTasks(JSON.parse(data));
        }

        if (Platform.OS !== "web") {
          await Notifications.requestPermissionsAsync();
        }
      } catch (error) {
        console.log("Erro ao carregar tarefas:", error);
      }
    }

    load();
  }, []);

  useEffect(() => {
    async function save() {
      try {
        await AsyncStorage.setItem(
          "@kronika_tasks",
          JSON.stringify(tasks)
        );
      } catch (error) {
        console.log("Erro ao salvar tarefas:", error);
      }
    }

    save();
  }, [tasks]);

  useEffect(() => {
    const timer = setInterval(() => {
      const now = new Date();

      const current =
        String(now.getHours()).padStart(2, "0") +
        ":" +
        String(now.getMinutes()).padStart(2, "0");

      tasks.forEach((item) => {
        if (
          item.time === current &&
          !item.done &&
          !item.notified &&
          Platform.OS === "web"
        ) {
          showToast(item.title);

          setTasks((oldTasks) =>
            oldTasks.map((task) =>
              task.id === item.id
                ? { ...task, notified: true }
                : task
            )
          );
        }
      });
    }, 2000);

    return () => clearInterval(timer);
  }, [tasks]);

  function showToast(message) {
    setToast(
      "⏳ FRAGILIDADE TEMPORAL: A linha do tempo exige sua ação agora em: " +
        message +
        "!"
    );

    Animated.sequence([
      Animated.timing(top, {
        toValue: 50,
        duration: 400,
        useNativeDriver: false,
      }),
      Animated.delay(4000),
      Animated.timing(top, {
        toValue: -80,
        duration: 400,
        useNativeDriver: false,
      }),
    ]).start();
  }

  async function scheduleNotification(
    taskTitle,
    taskRealm,
    taskDate,
    taskTime
  ) {
    if (Platform.OS === "web") {
      return true;
    }

    try {
      const [day, month, year] = taskDate.split("/").map(Number);
      const [hour, minute] = taskTime.split(":").map(Number);

      const notificationDate = new Date(
        year,
        month - 1,
        day,
        hour,
        minute,
        0
      );

      if (notificationDate <= new Date()) {
        Alert.alert(
          "Ponto Temporal Inválido",
          "Escolha uma data e horário futuros."
        );
        return false;
      }

      await Notifications.scheduleNotificationAsync({
        content: {
          title: "⏳ FRAGILIDADE TEMPORAL",
          body:
            "A linha do tempo exige sua ação agora em: " +
            taskTitle +
            " — " +
            taskRealm +
            "!",
          sound: true,
        },
        trigger: {
          type: Notifications.SchedulableTriggerInputTypes.DATE,
          date: notificationDate,
        },
      });

      return true;
    } catch (error) {
      console.log("Erro na notificação:", error);

      Alert.alert(
        "Erro Temporal",
        "Não foi possível programar o lembrete."
      );

      return false;
    }
  }

  async function addTask() {
    if (
      title.trim() === "" ||
      date.trim() === "" ||
      time.trim() === ""
    ) {
      Alert.alert(
        "Evento Incompleto",
        "Preencha o evento, a data e o horário."
      );
      return;
    }

    const notification = await scheduleNotification(
      title,
      realm,
      date,
      time
    );

    if (!notification) {
      return;
    }

    const task = {
      id: Date.now().toString(),
      title: title.trim(),
      realm,
      date,
      time,
      done: false,
      notified: false,
    };

    setTasks([...tasks, task]);
    setTitle("");
    setRealm("Plano Terreno");
    setDate("");
    setTime("");
    setModal(false);
  }

  function toggle(id) {
    setTasks(
      tasks.map((item) =>
        item.id === id
          ? {
              ...item,
              done: !item.done,
              notified: false,
            }
          : item
      )
    );
  }

  function remove(id) {
    setTasks(
      tasks.filter((item) => item.id !== id)
    );
  }

  return (
    <SafeAreaView style={styles.container}>
      <Animated.View style={[styles.toast, { top }]}>
        <Ionicons
          name="hourglass-outline"
          size={22}
          color="#D4AF37"
        />

        <Text style={styles.toastText}>
          {toast}
        </Text>
      </Animated.View>

      <View style={styles.header}>
        <Image
          source={require("./assets/plano_terreno.png")}
          style={styles.headerBackground}
        />

        <View style={styles.headerOverlay}>
          <Image
            source={require("./assets/logo.png")}
            style={styles.logo}
          />

          <Ionicons
            name="hourglass-outline"
            size={38}
            color="#D4AF37"
          />

          <Text style={styles.title}>
            AMPULHETA DE KRONIKA
          </Text>

          <Text style={styles.subtitle}>
            LINHAS DO TEMPO E DESTINOS
          </Text>
        </View>
      </View>

      <FlatList
        data={tasks}
        keyExtractor={(item) => item.id}
        contentContainerStyle={
          tasks.length === 0
            ? { flexGrow: 1 }
            : {
                paddingTop: 8,
                paddingBottom: 100,
              }
        }
        renderItem={({ item }) => {
          const selectedRealm = realms.find(
            (r) => r.name === item.realm
          );

          return (
            <View style={styles.card}>
              <Image
                source={
                  selectedRealm
                    ? selectedRealm.image
                    : require("./assets/plano_terreno.png")
                }
                style={styles.cardImage}
              />

              <View style={styles.cardContent}>
                <Text
                  style={[
                    styles.task,
                    item.done && styles.done,
                  ]}
                >
                  ⚔️ {item.title}
                </Text>

                <Text style={styles.realm}>
                  🌎 {item.realm}
                </Text>

                <Text style={styles.time}>
                  📅 {item.date} {"   "} ⏳ {item.time}
                </Text>
              </View>

              <TouchableOpacity
                onPress={() => toggle(item.id)}
                style={styles.iconButton}
              >
                <Ionicons
                  name={
                    item.done
                      ? "checkmark-circle"
                      : "ellipse-outline"
                  }
                  size={28}
                  color={
                    item.done
                      ? "#D4AF37"
                      : "#777"
                  }
                />
              </TouchableOpacity>

              <TouchableOpacity
                onPress={() => remove(item.id)}
                style={styles.iconButton}
              >
                <Ionicons
                  name="trash-outline"
                  size={23}
                  color="#B8860B"
                />
              </TouchableOpacity>
            </View>
          );
        }}
        ListEmptyComponent={
          <View style={styles.empty}>
            <Image
              source={require("./assets/kronika.png")}
              style={styles.emptyImage}
            />

            <Text style={styles.emptyTitle}>
              LINHA DO TEMPO VAZIA
            </Text>

            <Text style={styles.emptyText}>
              Cadastre um evento para proteger
              a linha temporal.
            </Text>
          </View>
        }
      />

      <TouchableOpacity
        style={styles.fab}
        onPress={() => setModal(true)}
      >
        <Ionicons
          name="add"
          size={34}
          color="#080B14"
        />
      </TouchableOpacity>

      <Modal
        visible={modal}
        animationType="slide"
      >
        <SafeAreaView style={styles.modal}>
          <Image
            source={require("./assets/logo.png")}
            style={styles.modalLogo}
          />

          <Text style={styles.modalTitle}>
            ⏳ NOVO EVENTO TEMPORAL
          </Text>

          <Text style={styles.label}>
            ⚔️ Evento Histórico
          </Text>

          <TextInput
            placeholder="Nome do evento"
            placeholderTextColor="#888"
            style={styles.input}
            value={title}
            onChangeText={setTitle}
          />

          <Text style={styles.label}>
            🌎 Reino Afetado
          </Text>

          <View style={styles.realmContainer}>
            {realms.map((item) => (
              <TouchableOpacity
                key={item.name}
                style={[
                  styles.realmButton,
                  realm === item.name &&
                    styles.realmSelected,
                ]}
                onPress={() => setRealm(item.name)}
              >
                <Image
                  source={item.image}
                  style={[
                    styles.realmImage,
                    realm === item.name &&
                      styles.realmImageSelected,
                  ]}
                />

                <Text
                  style={[
                    styles.realmText,
                    realm === item.name &&
                      styles.realmTextSelected,
                  ]}
                >
                  {item.name}
                </Text>

                <Text
                  style={[
                    styles.realmOriginal,
                    realm === item.name &&
                      styles.realmOriginalSelected,
                  ]}
                >
                  {item.original}
                </Text>
              </TouchableOpacity>
            ))}
          </View>

          <Text style={styles.label}>
            📅 Data do Evento
          </Text>

          <TextInput
            placeholder="DD/MM/AAAA"
            placeholderTextColor="#888"
            style={styles.input}
            value={date}
            onChangeText={setDate}
            keyboardType="numbers-and-punctuation"
            maxLength={10}
          />

          <Text style={styles.label}>
            ⏳ Ponto de Convergência Temporal
          </Text>

          <TextInput
            placeholder="Horário (20:30)"
            placeholderTextColor="#888"
            style={styles.input}
            value={time}
            onChangeText={setTime}
            keyboardType="numbers-and-punctuation"
            maxLength={5}
          />

          <TouchableOpacity
            style={styles.save}
            onPress={addTask}
          >
            <Ionicons
              name="hourglass-outline"
              size={22}
              color="#080B14"
            />

            <Text style={styles.saveText}>
              CONVERGIR EVENTO
            </Text>
          </TouchableOpacity>

          <TouchableOpacity
            onPress={() => setModal(false)}
            style={styles.cancel}
          >
            <Text style={styles.cancelText}>
              CANCELAR
            </Text>
          </TouchableOpacity>
        </SafeAreaView>
      </Modal>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: "#080B14",
  },

  header: {
    height: 205,
    position: "relative",
    overflow: "hidden",
    borderBottomWidth: 2,
    borderBottomColor: "#D4AF37",
  },

  headerBackground: {
    width: "100%",
    height: "100%",
    position: "absolute",
    opacity: 0.38,
  },

  headerOverlay: {
    flex: 1,
    alignItems: "center",
    justifyContent: "center",
    backgroundColor: "rgba(8,11,20,0.60)",
  },

  logo: {
    width: 180,
    height: 62,
    resizeMode: "contain",
    marginBottom: 2,
  },

  title: {
    color: "#F5F1E6",
    fontSize: 22,
    fontWeight: "bold",
    textAlign: "center",
    marginTop: 4,
  },

  subtitle: {
    color: "#D4AF37",
    fontSize: 11,
    marginTop: 5,
    letterSpacing: 2,
  },

  card: {
    backgroundColor: "#F5F1E6",
    marginHorizontal: 12,
    marginVertical: 6,
    borderRadius: 10,
    padding: 8,
    flexDirection: "row",
    alignItems: "center",
    borderWidth: 1,
    borderColor: "#D4AF37",
  },

  cardImage: {
    width: 70,
    height: 70,
    borderRadius: 8,
    marginRight: 10,
  },

  cardContent: {
    flex: 1,
  },

  task: {
    fontSize: 16,
    fontWeight: "bold",
    color: "#171D31",
  },

  done: {
    textDecorationLine: "line-through",
    color: "#999",
  },

  realm: {
    color: "#555",
    marginTop: 5,
    fontSize: 13,
  },

  time: {
    color: "#666",
    marginTop: 4,
    fontSize: 12,
  },

  iconButton: {
    padding: 5,
  },

  empty: {
    flex: 1,
    alignItems: "center",
    justifyContent: "center",
    paddingHorizontal: 20,
  },

  emptyImage: {
    width: "95%",
    height: 220,
    resizeMode: "contain",
    opacity: 0.8,
    marginBottom: 10,
  },

  emptyTitle: {
    color: "#F5F1E6",
    fontSize: 19,
    fontWeight: "bold",
    textAlign: "center",
  },

  emptyText: {
    color: "#AAA",
    textAlign: "center",
    marginTop: 8,
    fontSize: 14,
  },

  fab: {
    position: "absolute",
    right: 25,
    bottom: 25,
    width: 65,
    height: 65,
    borderRadius: 33,
    backgroundColor: "#D4AF37",
    justifyContent: "center",
    alignItems: "center",
    elevation: 8,
  },

  modal: {
    flex: 1,
    backgroundColor: "#080B14",
    padding: 20,
    justifyContent: "center",
  },

  modalLogo: {
    width: 150,
    height: 50,
    resizeMode: "contain",
    alignSelf: "center",
    marginBottom: 5,
  },

  modalTitle: {
    color: "#F5F1E6",
    fontSize: 21,
    fontWeight: "bold",
    textAlign: "center",
    marginBottom: 20,
  },

  label: {
    color: "#D4AF37",
    fontSize: 14,
    fontWeight: "bold",
    marginBottom: 7,
  },

  input: {
    backgroundColor: "#F5F1E6",
    borderRadius: 8,
    padding: 13,
    marginBottom: 13,
    fontSize: 16,
    color: "#171D31",
    borderWidth: 1,
    borderColor: "#D4AF37",
  },

  realmContainer: {
    flexDirection: "row",
    flexWrap: "wrap",
    justifyContent: "space-between",
    marginBottom: 12,
  },

  realmButton: {
    width: "31%",
    minHeight: 105,
    padding: 5,
    marginBottom: 7,
    borderRadius: 8,
    borderWidth: 1,
    borderColor: "#D4AF37",
    alignItems: "center",
    justifyContent: "center",
    backgroundColor: "#101522",
    overflow: "hidden",
  },

  realmSelected: {
    backgroundColor: "#D4AF37",
    borderColor: "#F5F1E6",
  },

  realmImage: {
    width: "100%",
    height: 57,
    borderRadius: 5,
    marginBottom: 5,
  },

  realmImageSelected: {
    borderWidth: 2,
    borderColor: "#080B14",
  },

  realmText: {
    color: "#F5F1E6",
    fontSize: 11,
    fontWeight: "bold",
    textAlign: "center",
  },

  realmTextSelected: {
    color: "#080B14",
  },

  realmOriginal: {
    color: "#AAA",
    fontSize: 8,
    marginTop: 2,
    textAlign: "center",
  },

  realmOriginalSelected: {
    color: "#333",
  },

  save: {
    backgroundColor: "#D4AF37",
    padding: 15,
    borderRadius: 8,
    alignItems: "center",
    justifyContent: "center",
    flexDirection: "row",
    marginBottom: 8,
  },

  saveText: {
    color: "#080B14",
    fontSize: 16,
    fontWeight: "bold",
    marginLeft: 8,
  },

  cancel: {
    padding: 10,
    alignItems: "center",
  },

  cancelText: {
    color: "#F5F1E6",
    fontSize: 15,
  },

  toast: {
    position: "absolute",
    left: 15,
    right: 15,
    backgroundColor: "#171D31",
    padding: 14,
    borderRadius: 10,
    zIndex: 999,
    elevation: 10,
    borderWidth: 1,
    borderColor: "#D4AF37",
    flexDirection: "row",
    alignItems: "center",
  },

  toastText: {
    color: "#F5F1E6",
    textAlign: "center",
    fontWeight: "bold",
    flex: 1,
    marginLeft: 8,
    fontSize: 12,
  },
});